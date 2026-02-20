using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Plasma_Apis.Data;
using Plasma_Apis.DTO_Models;
using Plasma_Apis.Models;
using System;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Plasma_Apis.Models.Event;

[ApiController]
[Route("api/[controller]")]
public class CalendarEventsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public CalendarEventsController(ApplicationDbContext db) => _db = db;


    [HttpPost]
    public async Task<ActionResult<CalendarEventDto>> Create([FromBody] CalendarEventCreateDto dto)
    {
        if (dto.StartUtc >= dto.EndUtc) return BadRequest("Start must be before End");

        // Validate sector/subdivision as before...
        var sector = await _db.Sectors.FindAsync(dto.SectorId);
        if (sector == null) return BadRequest("Sector not found");
        var subdivision = await _db.SubDivisions.FindAsync(dto.SubDivisionId);
        if (subdivision == null) return BadRequest("Subdivision not found");

        // Optional incharge load
        Employee? incharge = null;
        if (dto.InchargeEmployeeId.HasValue)
        {
            incharge = await _db.Employees.FindAsync(dto.InchargeEmployeeId.Value);
            if (incharge == null) return BadRequest("Incharge employee not found");
        }

        // --- Load only requested employees ---
        var empIds = dto.EmployeeIds ?? new List<int>();
        var employees = await _db.Employees
            .Where(e => empIds.Contains(e.Id))
            .Include(e => e.Department) // ensure department nav is loaded for DTO
            .ToListAsync();

        // validate missing employee ids
        var foundIds = employees.Select(e => e.Id).ToHashSet();
        var missing = empIds.Where(id => !foundIds.Contains(id)).ToList();
        if (missing.Any()) return BadRequest($"employeeIds not found: {string.Join(',', missing)}");

        // Preload activity type names/subtypes (like your existing code)
        var activityTypeIds = dto.Activities.Select(a => a.ActivityTypeId).Distinct().ToList();
        var subTypeIds = dto.Activities.SelectMany(a => a.SubTypeIds ?? new List<int>()).Distinct().ToList();
        var activityTypes = await _db.ActivityTypes.Where(at => activityTypeIds.Contains(at.Id)).ToListAsync();
        var subTypes = await _db.ActivitySubTypes.Where(st => subTypeIds.Contains(st.Id)).ToListAsync();

        var ev = new CalendarEvent
        {
            // Scalars
            SectorId = dto.SectorId,
            SectorName = sector?.Name ?? "",
            SubDivisionId = dto.SubDivisionId,
            SubDivisionName = subdivision?.Name ?? "",
            InchargeEmployeeId = dto.InchargeEmployeeId,
            InchargeName = incharge?.Name ?? "",
            StartUtc = dto.StartUtc.ToUniversalTime().UtcDateTime,
            EndUtc = dto.EndUtc.ToUniversalTime().UtcDateTime,
            Country = dto.Country,
            Cities = dto.ReplaceCities ? dto.Cities ?? new List<string>() : dto.Cities ?? new List<string>(),
            Status = dto.Status,
            Description = dto.Description,
            Visited = dto.Visited,
            MeetingsCompleted = dto.MeetingsCompleted,
            CompaniesVisited = dto.CompaniesVisited ?? string.Empty,
            EnquiriesReceived = dto.EnquiriesReceived,
            EnquiryComments = dto.EnquiryComments,
            ActionPoints = dto.ActionPoints,
        };

        // attach selected employees
        ev.EventEmployees = employees.Select(e => new EventEmployee
        {
            EmployeeId = e.Id,
            EmployeeName = e.Name ?? ""
        }).ToList();

        // attach activities+subtypes (your existing mapping)
        ev.EventActivities = dto.Activities.Select(a =>
        {
            var activityType = activityTypes.FirstOrDefault(at => at.Id == a.ActivityTypeId);
            return new EventActivityType
            {
                ActivityTypeId = a.ActivityTypeId,
                ActivityTypeName = activityType?.Name ?? "",
                SubTypes = (a.SubTypeIds ?? new List<int>()).Select(sid =>
                {
                    var s = subTypes.FirstOrDefault(st => st.Id == sid);
                    return new EventActivitySubType { ActivitySubTypeId = sid, ActivitySubTypeName = s?.Name ?? "" };
                }).ToList()
            };
        }).ToList();

        _db.CalendarEvents.Add(ev);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ev.Id }, Map(ev));
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<CalendarEventDto>>> List(
        [FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] int? employeeId)
    {
        if (to <= from) return BadRequest("Invalid range");

        var q = _db.CalendarEvents
            .Where(e => e.StartUtc < to && e.EndUtc > from)
            .Include(e => e.Sector)
            .Include(e => e.SubDivision)
            .Include(e => e.InchargeEmployee)
            .Include(e => e.EventEmployees).ThenInclude(ee => ee.Employee).ThenInclude(emp => emp.Department)
            .Include(e => e.EventActivities).ThenInclude(a => a.ActivityType)
            .Include(e => e.EventActivities).ThenInclude(a => a.SubTypes).ThenInclude(s => s.ActivitySubType)
            .AsQueryable();


        if (employeeId.HasValue)
            q = q.Where(e => e.EventEmployees.Any(ee => ee.EmployeeId == employeeId.Value));

        var list = await q.ToListAsync();
        return list.Select(Map).ToList();
    }



    [HttpGet("{id:int}")]
    public async Task<ActionResult<CalendarEventDto>> GetById(int id)
    {
        var ev = await _db.CalendarEvents
      .Include(e => e.InchargeEmployee)
      .Include(e => e.EventEmployees)              // ✅ must
          .ThenInclude(ee => ee.Employee)          // ✅ if you have navigation
              .ThenInclude(emp => emp.Department)  // ✅ for department name
      .Include(e => e.EventActivities)
          .ThenInclude(a => a.SubTypes)
      .FirstOrDefaultAsync(e => e.Id == id);

        if (ev == null) return NotFound();
        return Ok(Map(ev));
    }





    [HttpPut("{id:int}")]
    public async Task<ActionResult<CalendarEventDto>> Update(
        int id, [FromBody] CalendarEventCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var ev = await _db.CalendarEvents
            .Include(e => e.EventEmployees)
            .Include(e => e.EventActivities).ThenInclude(a => a.SubTypes)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (ev == null) return NotFound();

        if (dto.StartUtc >= dto.EndUtc)
            return BadRequest("Start must be before End");

        // -------- Coalesce collections --------
        var empIds = dto.EmployeeIds ?? new List<int>();
        var acts = dto.Activities ?? new List<ActivitySelectionDto>();

        // -------- Validate FKs (your existing checks) --------
        var missing = new List<string>();
        var sectorExists = await _db.Sectors.AnyAsync(s => s.Id == dto.SectorId);
        var subDivExists = await _db.SubDivisions.AnyAsync(d => d.Id == dto.SubDivisionId);

        if (!sectorExists) missing.Add($"sectorId={dto.SectorId}");
        if (!subDivExists) missing.Add($"subDivisionId={dto.SubDivisionId}");

        //if (!await _db.Sectors.AnyAsync(s => s.Id == dto.SectorId))
        //    missing.Add($"sectorId={dto.SectorId}");

        //if (!await _db.SubDivisions.AnyAsync(d => d.Id == dto.SubDivisionId))
        //    missing.Add($"subDivisionId={dto.SubDivisionId}");

        if (dto.InchargeEmployeeId.HasValue &&
            !await _db.Employees.AnyAsync(e => e.Id == dto.InchargeEmployeeId.Value))
            missing.Add($"inchargeEmployeeId={dto.InchargeEmployeeId}");

        // employees -> names
        var empNameById = await _db.Employees
            .Where(e => empIds.Contains(e.Id))
            .Select(e => new { e.Id, e.Name })
            .ToDictionaryAsync(x => x.Id, x => x.Name ?? string.Empty);

        var existingEmpIds = empNameById.Keys.ToList();
        var badEmpIds = empIds.Except(existingEmpIds).ToList();
        if (badEmpIds.Count > 0)
            missing.Add($"employeeIds[{string.Join(",", badEmpIds)}]");

        // activity type / subtype validation + preload names
        var typeIds = acts.Select(a => a.ActivityTypeId).Distinct().ToList();
        var subIds = acts.SelectMany(a => a.SubTypeIds ?? new List<int>()).Distinct().ToList();

        var typeNameById = await _db.ActivityTypes
            .Where(t => typeIds.Contains(t.Id))
            .Select(t => new { t.Id, t.Name })
            .ToDictionaryAsync(x => x.Id, x => x.Name ?? string.Empty);

        var subInfo = await _db.ActivitySubTypes
            .Where(s => subIds.Contains(s.Id))
            .Select(s => new { s.Id, s.Name, s.ActivityTypeId })
            .ToListAsync();

        var subNameById = subInfo.ToDictionary(x => x.Id, x => x.Name ?? string.Empty);
        var subParentById = subInfo.ToDictionary(x => x.Id, x => x.ActivityTypeId);

        // parent/child consistency
        foreach (var a in acts)
        {
            foreach (var sid in (a.SubTypeIds ?? new List<int>()))
            {
                if (!subParentById.TryGetValue(sid, out var parentType) || parentType != a.ActivityTypeId)
                    missing.Add($"subTypeId {sid} !belongsTo typeId {a.ActivityTypeId}");
            }
        }

        // activity type existence
        var badTypeIds = typeIds.Where(id2 => !typeNameById.ContainsKey(id2)).ToList();
        if (badTypeIds.Count > 0)
            missing.Add($"activityTypeIds[{string.Join(",", badTypeIds)}]");

        if (missing.Count > 0)
            return BadRequest("Invalid fields: " + string.Join("; ", missing));

        // -------- Scalars --------
        Employee? incharge = null;
        if (dto.InchargeEmployeeId.HasValue)
            incharge = await _db.Employees.FindAsync(dto.InchargeEmployeeId.Value);

        ev.MeetingsCompleted = dto.MeetingsCompleted;
        ev.CompaniesVisited = dto.CompaniesVisited ?? ev.CompaniesVisited;
        ev.EnquiriesReceived = dto.EnquiriesReceived;
        ev.EnquiryComments = dto.EnquiryComments;
        ev.ActionPoints = dto.ActionPoints;

        ev.SectorId = dto.SectorId;
        ev.SubDivisionId = dto.SubDivisionId;
        ev.InchargeEmployeeId = dto.InchargeEmployeeId;
        ev.InchargeName = incharge?.Name ?? string.Empty; // keep non-null
        ev.StartUtc = dto.StartUtc.ToUniversalTime().UtcDateTime;
        ev.EndUtc = dto.EndUtc.ToUniversalTime().UtcDateTime;
        ev.Country = dto.Country;
        // ✅ Preserve cities unless explicitly provided
        if (dto.ReplaceCities && dto.Cities != null)
        {
            ev.Cities = dto.Cities;
        }


        ev.Status = dto.Status;
        ev.Description = dto.Description;
        ev.Visited = dto.Visited;

        // -------- Replace employees (with names) --------
        ev.EventEmployees.Clear();
        foreach (var idEmp in empIds.Distinct())
        {
            ev.EventEmployees.Add(new EventEmployee
            {
                EmployeeId = idEmp,
                EmployeeName = empNameById.TryGetValue(idEmp, out var n) ? n : string.Empty
            });
        }

        // -------- Replace activities + subtypes (with names) --------
        foreach (var old in ev.EventActivities.ToList())
            _db.RemoveRange(old.SubTypes);
        _db.RemoveRange(ev.EventActivities);
        ev.EventActivities.Clear();

        foreach (var a in acts)
        {
            var evAct = new EventActivityType
            {
                ActivityTypeId = a.ActivityTypeId,
                ActivityTypeName = typeNameById.TryGetValue(a.ActivityTypeId, out var tn) ? tn : string.Empty,
                SubTypes = (a.SubTypeIds ?? new List<int>())
                    .Distinct()
                    .Select(sid => new EventActivitySubType
                    {
                        ActivitySubTypeId = sid,
                        ActivitySubTypeName = subNameById.TryGetValue(sid, out var sn) ? sn : string.Empty
                    })
                    .ToList()
            };
            ev.EventActivities.Add(evAct);
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest($"DbUpdateException: {ex.InnerException?.Message ?? ex.Message}");
        }

        return await GetById(id);
    }



    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await _db.CalendarEvents.FindAsync(id);
        if (ev == null) return NotFound();
        _db.CalendarEvents.Remove(ev);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static CalendarEventDto Map(CalendarEvent ev)
    {

        return new CalendarEventDto
        {
            Id = ev.Id,
            SectorId = ev.SectorId,
            SectorName = ev.Sector?.Name ?? "",
            SubDivisionId = ev.SubDivisionId,
            SubDivisionName = ev.SubDivision?.Name ?? "",
            InchargeEmployeeId = ev.InchargeEmployeeId,
            InchargeName = ev.InchargeEmployee?.Name ?? "",
            Employees = ev.EventEmployees.Select(ee => new EmployeeDto
            {
                Id = ee.EmployeeId,
                Name = ee.Employee?.Name ?? ee.EmployeeName ?? "",
                DepartmentId = ee.Employee?.DepartmentId ?? 0,
                DepartmentName = ee.Employee?.Department?.Name ?? ""
            }).ToList(),
            Activities = ev.EventActivities.Select(a => new ActivityTypeWithSubsDto
            {
                ActivityTypeId = a.ActivityTypeId,
                ActivityTypeName = a.ActivityType?.Name ?? "",
                SubTypes = a.SubTypes.Select(s => new ActivitySubDto
                {
                    Id = s.ActivitySubTypeId,
                    Name = s.ActivitySubType?.Name ?? ""
                }).ToList()
            }).ToList(),

            // ✅ Also send India local (optional)

            StartUtc = ev.StartUtc.UtcDateTime,
            EndUtc = ev.EndUtc.UtcDateTime,
            Country = ev.Country,
            Cities = ev.Cities,
            Status = ev.Status,
            Description = ev.Description,
            Visited = ev.Visited,
            MeetingsCompleted = ev.MeetingsCompleted,
            CompaniesVisited = ev.CompaniesVisited,
            EnquiriesReceived = ev.EnquiriesReceived,
            EnquiryComments = ev.EnquiryComments,
            ActionPoints = ev.ActionPoints
        };
    }


    [HttpPut("{id}/visited")]
    public async Task<IActionResult> UpdateVisited(int id, [FromBody] VisitedDto dto)
    {
        var ev = await _db.CalendarEvents.FindAsync(id);
        if (ev == null) return NotFound();
        ev.Visited = dto.Visited;
        await _db.SaveChangesAsync();
        return Ok();
    }
    public record VisitedDto(bool Visited);


    [HttpGet("CountryVisits")]
    public async Task<IActionResult> GetCountryVisits([FromQuery] DateTime from, [FromQuery] DateTime to, int? employeeId)
    {
        // Step 1: Filter by date and optionally by employee
        var query = _db.CalendarEvents
            .Where(e => e.StartUtc >= from && e.EndUtc <= to);

        if (employeeId.HasValue)
            query = query.Where(e => e.InchargeEmployeeId == employeeId.Value);

        // Step 2: Materialize to list (client-side)
        var events = await query.AsNoTracking().ToListAsync();

        // Step 3: Filter only visited events (Visited == true)
        var result = events
            .Where(e => e.Visited.HasValue && e.Visited.Value) // ✅ nullable-safe
            .SelectMany(e =>
            {
                var cities = e.Cities ?? new List<string>();
                return cities.Select(city => new
                {
                    Country = e.Country ?? "",
                    City = city ?? "",
                    Month = e.StartUtc.Month
                });
            })
            .GroupBy(x => new { x.Country, x.City, x.Month })
            .Select(g => new
            {
                g.Key.Country,
                g.Key.City,
                g.Key.Month,
                Count = g.Count()
            })
            .ToList();

        return Ok(result);
    }


    [HttpGet("EmployeeBookings")]
    public async Task<ActionResult<IEnumerable<EmployeeBookingDto>>> GetEmployeeBookings(
      [FromQuery] DateTime fromUtc,
      [FromQuery] DateTime toUtc)
    {
        if (toUtc <= fromUtc)
            return BadRequest("toUtc must be after fromUtc.");

        // Get all calendar events in the date range
        var events = await _db.CalendarEvents
            .Where(e => e.StartUtc < toUtc && e.EndUtc > fromUtc)
            .Include(e => e.InchargeEmployee)
            .Include(e => e.EventEmployees)
            .ToListAsync();

        var bookings = new List<EmployeeBookingDto>();

        foreach (var ev in events)
        {
            // Add incharge
            if (ev.InchargeEmployeeId.HasValue)
            {
                bookings.Add(new EmployeeBookingDto
                {
                    EmployeeId = ev.InchargeEmployeeId.Value,
                    StartUtc = ev.StartUtc.UtcDateTime,
                    EndUtc = ev.EndUtc.UtcDateTime
                });
            }

            // Add assigned event employees
            foreach (var ee in ev.EventEmployees)
            {
                bookings.Add(new EmployeeBookingDto
                {
                    EmployeeId = ee.EmployeeId,
                    StartUtc = ev.StartUtc.UtcDateTime,
                    EndUtc = ev.EndUtc.UtcDateTime
                });
            }
        }

        return Ok(bookings);
    }

    [HttpGet("EmployeesWithScheduledEvents")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployeesWithScheduledEvents(
    [FromQuery] DateTime fromUtc,
    [FromQuery] DateTime toUtc)
    {
        if (toUtc <= fromUtc)
            return BadRequest("toUtc must be after fromUtc.");

        // Query CalendarEvents to get all events in the date range
        var eventsQuery = _db.CalendarEvents
            .Where(e => e.StartUtc < toUtc && e.EndUtc > fromUtc)
            .Include(e => e.InchargeEmployee)  // Incharge employee details
            .Include(e => e.EventEmployees)    // Other assigned employees
            .AsQueryable();

        // Collect all employee IDs from Incharge and EventEmployees
        var employeeIds = new HashSet<int>();

        // Add Incharge employees
        var inchargeEmployees = await eventsQuery
            .Select(e => e.InchargeEmployeeId)
            .ToListAsync();

        employeeIds.UnionWith(inchargeEmployees.Where(id => id.HasValue).Select(id => id.Value));

        // Add assigned members from EventEmployees
        var assignedEmployees = await eventsQuery
            .SelectMany(e => e.EventEmployees)
            .Select(ee => ee.EmployeeId)
            .ToListAsync();

        employeeIds.UnionWith(assignedEmployees);

        // Fetch employee details
        var employees = await _db.Employees
            .Where(e => employeeIds.Contains(e.Id))
            .Include(e => e.Department) // Include department information for each employee
            .ToListAsync();

        // Map to EmployeeDto for response
        var employeeDtos = employees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            Name = e.Name,
            DepartmentName = e.Department?.Name ?? "Unknown" // Handle nullable department name
        }).ToList();

        return Ok(employeeDtos);
    }
  


    [HttpGet("MeetingsReport")]
    public async Task<ActionResult<List<MeetingReportDto>>> GetMeetingsReport(
      [FromQuery] DateTimeOffset from,
      [FromQuery] DateTimeOffset to,
      [FromQuery] int? employeeId
  )
    {
        if (from > to)
            return BadRequest("'from' must be earlier than or equal to 'to'.");

        var fromUtc = from.ToUniversalTime();
        var toUtc = to.ToUniversalTime();

        var query = _db.CalendarEvents
            .AsNoTracking()
            .Where(e =>
                e.StartUtc <= toUtc &&
                e.EndUtc >= fromUtc
            );

        if (employeeId.HasValue)
        {
            query = query.Where(e =>
                e.InchargeEmployeeId == employeeId ||
                e.EventEmployees.Any(ee => ee.EmployeeId == employeeId)
            );
        }

        var result = await query
            .Select(e => new MeetingReportDto
            {
                Id = e.Id,
                Date = e.StartUtc,
                Country = e.Country ?? "",
                Cities = e.Cities,
                Activities = string.Join(", ",
                    e.EventActivities
                        .SelectMany(a => a.SubTypes)
                        .Select(s => s.ActivitySubTypeName)
                        .Distinct()
                ),
                MeetingsCompleted = e.MeetingsCompleted,
                CompaniesVisited = e.CompaniesVisited,
                EnquiriesReceived = e.EnquiriesReceived,
                EnquiryComments = e.EnquiryComments,
                ActionPoints = e.ActionPoints
            })
            .ToListAsync();

        return Ok(result);
    }


}