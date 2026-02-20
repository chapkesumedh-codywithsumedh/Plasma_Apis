using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Plasma_Apis.Data;
using Plasma_Apis.DTO_Models;
using Plasma_Apis.Models;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
//using ClosedXML.Excel;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Globalization;

namespace Plasma_Apis.Controllers
{
    [ApiController]
    [Route("api/enquiry")]


    public class EnquiryController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public EnquiryController(ApplicationDbContext db)
        {
            _db = db;
        }


        // ✅ GET: api/enquiry
        [HttpGet]
        public async Task<IActionResult> GetEnquiries()
        {
            var data = await _db.DashboardRawDataRecords
                .AsNoTracking()
                .OrderByDescending(x => x.Enquiry_Date)
                .Take(1000)
                .ToListAsync();

            return Ok(data);
        }

        // ✅ GET: api/enquiry/status/Confirmed
        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var data = await _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x => x.Status == status)
                .ToListAsync();

            return Ok(data);
        }

        // ✅ GET: api/enquiry/date?from=2025-01-01&to=2025-01-31
        [HttpGet("date")]
        public async Task<IActionResult> GetByDate([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            if (to < from) return BadRequest("Invalid range: to must be >= from");

            var start = from.Date;
            var endExclusive = to.Date.AddDays(1); // include full 'to' day

            var data = await _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                    x.Enquiry_Date.Value >= start &&
                    x.Enquiry_Date.Value < endExclusive
                )
                .ToListAsync();

            return Ok(data);
        }



        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardSummary(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            // ===============================
            // ✅ BASE QUERY (USE EVERYWHERE)
            // ===============================
            var baseQuery = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                 x.Enquiry_Date.Value >= startDate &&
x.Enquiry_Date.Value < endDate &&
                    x.Status != null &&
                    x.Status.Trim().ToUpper() != "TRANSFER"
                );

            // ===============================
            // TOTAL ENQUIRIES
            // ===============================
            int totalEnquiries = await baseQuery.CountAsync();

            decimal totalValueReceived = await baseQuery
                .SumAsync(x => x.Amount_AED ?? 0);


            // ===============================
            // NOT QUOTED
            // ===============================
            int enquiriesYetToQuote = await baseQuery
                .CountAsync(x =>
                    // Job No empty
                    (x.Job_No == null || x.Job_No.Trim() == "")
                    &&
                    // Quoted empty
                    (x.Quoted == null || x.Quoted.Trim() == "" || x.Quoted.Trim().ToLower() == "nan")
                );



            // ===============================
            // JOB AWARDED
            // ===============================
            var awardedQuery = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                    x.Enquiry_Date.Value >= startDate &&
                    x.Enquiry_Date.Value < endDate &&
                    x.Status != null &&
                    (
                        x.Status.ToUpper().Contains("JOB AWARDED") ||
                        x.Status.ToUpper().Contains("CONFIRM/QUOT") ||
                        x.Status.ToUpper().Contains("CONFIRMED") ||
                          x.Status.ToUpper().Contains("CONFIRM")
                    )
                );

            int totalAwardedJobs = await awardedQuery.CountAsync();

            decimal totalValueAwarded = await awardedQuery
                .SumAsync(x => x.Amount_AED ?? 0);

            // ===============================
            // LOST / CANCELLED
            // ===============================
            int totalLost = await baseQuery
                .CountAsync(x => x.Status!.Trim().ToUpper() == "LOST");

            int totalCancelled = await baseQuery
                .CountAsync(x => x.Status!.Trim().ToUpper() == "CANCEL");

            decimal valueLost = await baseQuery
                .Where(x => x.Status!.Trim().ToUpper() == "LOST")
                .SumAsync(x => x.Amount_AED ?? 0);

            decimal valueCancelled = await baseQuery
                .Where(x => x.Status!.Trim().ToUpper() == "CANCEL")
                .SumAsync(x => x.Amount_AED ?? 0);

            // ===============================
            // FOLLOW UPS
            // ===============================
            decimal totalValueUnderFollowUps = await baseQuery
       .Where(x =>
           x.next_followup.HasValue
           &&
           (
               // ✅ Include blank / null status
               string.IsNullOrWhiteSpace(x.Status)

               // ✅ Include bid statuses
               || x.Status.ToUpper().Contains("BID ENQUIRY")
               || x.Status.ToUpper().Contains("BID/QUOT")

               // ✅ Include everything NOT in excluded list
               || !(
                   x.Status.ToUpper().Contains("LOST") ||
                   x.Status.ToUpper().Contains("JOB AWARDED") ||
                   x.Status.ToUpper().Contains("CANCEL") ||
                   x.Status.ToUpper().Contains("CONFIRM/QUOT") ||
                   x.Status.ToUpper().Contains("TRANSFER")
               )
           )
       )
       .SumAsync(x => x.Amount_AED ?? 0);
            // ===============================
            // COMPANIES
            // ===============================
            int numberOfCompanies = await baseQuery
                .Where(x => !string.IsNullOrWhiteSpace(x.Company))
                .Select(x => x.Company!)
                .Distinct()
                .CountAsync();

            // ===============================
            // RESPONSE
            // ===============================
            var result = new DashboardSummaryDto
            {
                TotalEnquiries = totalEnquiries,
                NumberOfCompanies = numberOfCompanies,
                TotalAwardedJobs = totalAwardedJobs,
                TotalValueAwarded = totalValueAwarded,
                TotalEnquiriesLost = totalLost,
                TotalEnquiriesCancelled = totalCancelled,
                TotalEnquiriesYetToQuote = enquiriesYetToQuote,
                TotalValueReceived = totalValueReceived,
                TotalValueLost = valueLost,
                TotalValueCancelled = valueCancelled,
                TotalValueUnderFollowUps = totalValueUnderFollowUps
            };


            return Ok(result);
        }



        [HttpGet("ranges")]
        public async Task<IActionResult> GetRanges(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            // ✅ Extract user info from JWT token
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var employeeName = User.FindFirst("employeeName")?.Value;

            // Base query
            var baseQuery = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                    x.Enquiry_Date.Value >= startDate &&
                    x.Enquiry_Date.Value < endDate &&
                    x.Status != null &&
                    x.Status.Trim().ToUpper() != "TRANSFER"
                );

            // ✅ MARKETING PERSON FILTER
            if (userRole != null &&
                userRole.Equals("MarketingPerson", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(employeeName))
            {
                // Filter to show only enquiries where their name appears in Marketing_In_Charge
                // Case-insensitive and partial match (e.g., "Ajai Kumar" matches "Ajai")
                baseQuery = baseQuery.Where(x =>
                    x.Marketing_In_Charge != null &&
                    x.Marketing_In_Charge.ToLower().Contains(employeeName.ToLower())
                );
            }

            var ranges = new List<(string label, decimal min, decimal max, bool isOpenEnd)>
    {
        ("Enqs 0 – 500 AED",              0m,        500m,        false),
        ("Enqs 500 – 19,999.99 AED",      500m,      19999.99m,   false),
        ("Enqs 20,000 – 49,999.99 AED",   20000m,    49999.99m,   false),
        ("Enqs 50,000 – 99,999.99 AED",   50000m,    99999.99m,   false),
        ("Enqs 100,000 – 249,999.99 AED", 100000m,   249999.99m,  false),
        ("Enqs 250,000 – 499,999.99 AED", 250000m,   499999.99m,  false),
        ("Enqs above 500,000 AED",        500000m,   0m,          true),
    };

            var result = new List<EnquiryRangeDto>();

            foreach (var r in ranges)
            {
                var sliceQuery = baseQuery
                    .Where(x => x.Amount_AED.HasValue)
                    .Where(x =>
                        r.isOpenEnd
                            ? x.Amount_AED.Value >= r.min
                            : x.Amount_AED.Value >= r.min && x.Amount_AED.Value <= r.max
                    );

                var total = await sliceQuery.CountAsync();

                var companies = await sliceQuery
                    .Where(x => !string.IsNullOrWhiteSpace(x.Company))
                    .GroupBy(x => x.Company!)
                    .Select(g => new EnquiryCompanyDto
                    {
                        Name = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .ToListAsync();

                result.Add(new EnquiryRangeDto
                {
                    Category = r.label,
                    MinAed = r.min,
                    MaxAed = r.isOpenEnd ? 999999999999m : r.max,
                    Total = total,
                    Companies = companies
                });
            }

            return Ok(result);
        }

        [HttpGet("company-enquiries")]
        public async Task<IActionResult> GetCompanyEnquiries(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] string? company,
        [FromQuery] decimal? minAed,
        [FromQuery] decimal? maxAed,
        [FromQuery] string? kpiType
    )
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            // ✅ Extract user info from JWT token
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var employeeName = User.FindFirst("employeeName")?.Value;

            // Base query
            var query = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                    x.Enquiry_Date.Value >= startDate &&
                    x.Enquiry_Date.Value < endDate &&
                    (x.Status == null || x.Status.Trim().ToUpper() != "TRANSFER")
                );

            // ✅ ROLE-BASED FILTERING (Same logic for both roles)
            if (!string.IsNullOrWhiteSpace(userRole) && !string.IsNullOrWhiteSpace(employeeName))
            {
                // ✅ MARKETING PERSON FILTER
                if (userRole.Equals("MarketingPerson", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x =>
                        x.Marketing_In_Charge != null &&
                        x.Marketing_In_Charge.ToLower().Contains(employeeName.ToLower())
                    );
                }
                // ✅ TECHNICAL PERSON FILTER (Same logic, different field)
                else if (userRole.Equals("TechnicalPerson", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x =>
                        x.Person_In_Charge != null &&
                        x.Person_In_Charge.ToLower().Contains(employeeName.ToLower())
                    );
                    // ❌ REMOVED: Branch filtering - not needed!
                }
                // ✅ Admin, Manager, Senior Manager see everything
            }

            // Company filter (from query params - applies to all roles)
            if (!string.IsNullOrWhiteSpace(company) &&
                !company.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.Company == company);
            }

            // Amount filter
            if (minAed.HasValue)
            {
                if (maxAed.HasValue && maxAed.Value > 0)
                {
                    query = query.Where(x =>
                        (x.Amount_AED ?? 0) > minAed.Value &&
                        (x.Amount_AED ?? 0) <= maxAed.Value
                    );
                }
                else
                {
                    query = query.Where(x =>
                        (x.Amount_AED ?? 0) > minAed.Value
                    );
                }
            }

            // KPI Type filter
            if (!string.IsNullOrWhiteSpace(kpiType))
            {
                switch (kpiType.ToUpper())
                {
                    case "AWARDED":
                        query = query.Where(x =>
                            x.Status != null &&
                            (
                                x.Status.ToUpper().Contains("JOB AWARDED") ||
                                x.Status.ToUpper().Contains("CONFIRM/QUOT") ||
                                x.Status.ToUpper().Contains("CONFIRMED")
                            )
                        );
                        break;

                    case "YET_TO_QUOTE":
                        query = query.Where(x =>
                            (x.Job_No == null || x.Job_No.Trim() == "")
                            &&
                            (x.Quoted == null ||
                             x.Quoted.Trim() == "" ||
                             x.Quoted.Trim().ToLower() == "nan")
                        );
                        break;

                    case "FOLLOWUP":
                    case "FOLLOW_UP":
                        query = query.Where(x =>
                            x.next_followup.HasValue
                            &&
                            (
                                string.IsNullOrWhiteSpace(x.Status)
                                || x.Status.ToUpper().Contains("BID ENQUIRY")
                                || x.Status.ToUpper().Contains("BID/QUOT")
                                || !(
                                    x.Status.ToUpper().Contains("LOST") ||
                                    x.Status.ToUpper().Contains("JOB AWARDED") ||
                                    x.Status.ToUpper().Contains("CANCEL") ||
                                    x.Status.ToUpper().Contains("CONFIRM/QUOT") ||
                                    x.Status.ToUpper().Contains("TRANSFER")
                                )
                            )
                        );
                        break;

                    case "LOST":
                        query = query.Where(x =>
                            x.Status != null &&
                            x.Status.ToUpper().Contains("LOST")
                        );
                        break;

                    case "CANCELLED":
                        query = query.Where(x =>
                            x.Status != null &&
                            x.Status.ToUpper().Contains("CANCEL")
                        );
                        break;

                    case "RECEIVED":
                    case "ALL":
                    default:
                        break;
                }
            }

            var list = await query
                .OrderByDescending(x => x.Enquiry_Date)
                .Select(x => new CompanyEnquiryRowDto
                {
                    Id = x.Id,
                    EnquiryReceivedDate = x.Enquiry_Date,
                    ClientName = x.Client_Name ?? "",
                    FoNumber = x.Quoted ?? "",
                    ContactPerson = x.Contact_Person ?? "",
                    Scope = x.Description ?? x.Brief_Of_Job ?? "",
                    EnquiryValueAed = x.Amount_AED ?? 0,
                    SubmissionDeadline = x.expected_date,
                    Status = x.Status ?? "",
                    MarketingPIC = x.Marketing_In_Charge ?? "",
                    QuotationPIC = x.Person_In_Charge ?? "",
                    NextFollowup = x.next_followup,
                    Remarks = x.Remarks ?? "",
                    BookNo = x.Book_No ?? "",
                    Client_Type = x.Client_Type ?? "",
                    Country = x.Country ?? "",
                    ContactNumber = x.Contact_Number ?? "",
                    Email = x.Email ?? "",
                    Branch = x.Company ?? ""
                })
                .ToListAsync();

            return Ok(list);
        }

        // AFTER (CORRECT)
        [HttpPost("company-enquiry/{id}/status-update")]
        public async Task<IActionResult> AddStatusUpdate(
            int id,
            [FromBody] AddStatusUpdateDto dto)  // ✅ CORRECT DTO
        {
            var enquiry = await _db.DashboardRawDataRecords
                .FirstOrDefaultAsync(x => x.Id == id);

            if (enquiry == null)
                return NotFound("Enquiry not found");

            var statusUpdate = new StatusUpdateHistory
            {
                EnquiryId = id,
                StatusUpdate = dto.StatusUpdate,
                StatusUpdateDate = DateTime.UtcNow,
                UpdatedBy = dto.UpdatedBy,
                Remarks = dto.Remarks
            };

            _db.StatusUpdateHistories.Add(statusUpdate);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Status update added successfully", statusUpdate });
        }
        public class AddStatusUpdateDto
        {
            public string StatusUpdate { get; set; }
            public string? UpdatedBy { get; set; }
            public string? Remarks { get; set; }
        }

        [HttpGet("company-enquiry/{id}/status-updates")]
        public async Task<IActionResult> GetStatusUpdates(int id)
        {
            var updates = await _db.StatusUpdateHistories
                .Where(x => x.EnquiryId == id)
                .OrderByDescending(x => x.StatusUpdateDate)
                .Select(x => new StatusUpdateDto
                {
                    Id = x.Id,
                    StatusUpdate = x.StatusUpdate,
                    StatusUpdateDate = x.StatusUpdateDate,
                    UpdatedBy = x.UpdatedBy,
                    Remarks = x.Remarks
                })
                .ToListAsync();

            return Ok(updates);
        }


        [HttpPut("company-enquiry/{id}")]
        public async Task<IActionResult> UpdateCompanyEnquiry(
           int id,
           [FromBody] CompanyEnquiryUpdateDto dto)
        {
            var entity = await _db.DashboardRawDataRecords
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return NotFound("Enquiry not found");

            entity.Enquiry_Date = dto.EnquiryReceivedDate ?? entity.Enquiry_Date;
            entity.Client_Name = dto.ClientName ?? entity.Client_Name;
            entity.Client_Type = dto.Client_Type ?? entity.Client_Type;
            entity.Quoted = dto.FoNumber ?? entity.Quoted;
            entity.Contact_Person = dto.ContactPerson ?? entity.Contact_Person;
            entity.Contact_Number = dto.ContactNumber ?? entity.Contact_Number;
            entity.Email = dto.Email ?? entity.Email;
            entity.Description = dto.Scope ?? entity.Description;
            entity.Amount_AED = dto.EnquiryValueAed ?? entity.Amount_AED;
            entity.expected_date = dto.SubmissionDeadline ?? entity.expected_date;
            entity.Status = dto.Status ?? entity.Status;
            entity.Marketing_In_Charge = dto.MarketingPIC ?? entity.Marketing_In_Charge;

            // ✅ Insert into history table instead
            if (!string.IsNullOrWhiteSpace(dto.StatusUpdate))
            {
                var history = new StatusUpdateHistory
                {
                    EnquiryId = id,
                    StatusUpdate = dto.StatusUpdate,
                    StatusUpdateDate = DateTime.UtcNow,
                    UpdatedBy = dto.UpdatedBy,
                    Remarks = dto.Remarks
                };

                _db.StatusUpdateHistories.Add(history);
            }


            await _db.SaveChangesAsync();
            return Ok(new { message = "Updated successfully" });
        }

        //=======================================================================================================================================


        [HttpGet("awarded-ranges")]
        public async Task<IActionResult> GetAwardedRanges(
      [FromQuery] int year,
      [FromQuery] int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            var awardedQuery = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Status_Date.HasValue &&
                    x.Status_Date.Value >= startDate &&
                    x.Status_Date.Value < endDate &&
                    x.Amount_AED.HasValue &&
                    x.Status != null &&
                    x.Status != "TRANSFER" && // ✅ safer
                    (
                        x.Status.Contains("JOB AWARDED") ||
                        x.Status.Contains("CONFIRM/QUOT") ||
                        x.Status.Contains("CONFIRMED")
                    )
                );

            var ranges = GetAwardRanges();

            var result = new List<AwardedRangeDto>();

            foreach (var r in ranges)
            {
                var sliceQuery = awardedQuery.Where(x =>
                    r.IsOpenEnd
                        ? x.Amount_AED >= r.Min
                        : x.Amount_AED >= r.Min && x.Amount_AED <= r.Max
                );

                var data = await sliceQuery
                    .GroupBy(x => 1)
                    .Select(g => new
                    {
                        Count = g.Count(),
                        Value = g.Sum(x => x.Amount_AED) ?? 0
                    })
                    .FirstOrDefaultAsync();

                result.Add(new AwardedRangeDto
                {
                    Category = r.Label,
                    TotalCount = data?.Count ?? 0,
                    TotalValue = data?.Value ?? 0
                });
            }

            return Ok(result);
        }


        [HttpGet("awarded-ranges-enq-date")]
        public async Task<IActionResult> GetAwardedRangesByEnquiryDate(
       [FromQuery] int year,
       [FromQuery] int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            var awardedQuery = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                    x.Enquiry_Date.Value >= startDate &&
                    x.Enquiry_Date.Value < endDate &&
                    x.Amount_AED.HasValue &&
                    x.Status != null &&
                    x.Status != "TRANSFER" &&
                    (
                        x.Status.Contains("JOB AWARDED") ||
                        x.Status.Contains("CONFIRM/QUOT") ||
                        x.Status.Contains("CONFIRMED")
                    )
                );

            var ranges = GetAwardRanges();
            var result = new List<AwardedRangeDto>();

            foreach (var r in ranges)
            {
                var sliceQuery = awardedQuery.Where(x =>
                    r.IsOpenEnd
                        ? x.Amount_AED >= r.Min
                        : x.Amount_AED >= r.Min && x.Amount_AED <= r.Max
                );

                var data = await sliceQuery
                    .GroupBy(x => 1)
                    .Select(g => new
                    {
                        Count = g.Count(),
                        Value = g.Sum(x => x.Amount_AED) ?? 0
                    })
                    .FirstOrDefaultAsync();

                result.Add(new AwardedRangeDto
                {
                    Category = r.Label,
                    TotalCount = data?.Count ?? 0,
                    TotalValue = data?.Value ?? 0
                });
            }

            return Ok(result);
        }

        //=======================================================================
        // BRANCH AWARDED ENDPOINTS - CORRECTED
        //=======================================================================

        [HttpGet("branch-awarded")]
        public async Task<IActionResult> GetBranchAwarded(
        [FromQuery] int year,
        [FromQuery] int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            var awardedQuery = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Status_Date.HasValue &&
                    x.Status_Date.Value >= start &&
                    x.Status_Date.Value < end &&
                    x.Amount_AED.HasValue &&
                    x.Status != null &&
                    x.Status != "TRANSFER" &&
                    (
                        x.Status.Contains("JOB AWARDED") ||
                        x.Status.Contains("CONFIRM/QUOT") ||
                        x.Status.Contains("CONFIRMED")
                    ) &&
                    !string.IsNullOrWhiteSpace(x.Company)
                );

            var result = await awardedQuery
                .GroupBy(x => x.Company)
                .Select(g => new
                {
                    Company = g.Key,
                    AwardedCount = g.Count(),
                    AwardedValue = g.Sum(x => x.Amount_AED) ?? 0
                })
                .OrderByDescending(x => x.AwardedValue)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("branch-awarded-enquiry-date")]
        public async Task<IActionResult> GetBranchAwardedByEnquiryDate(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            // ✅ FIXED: Same status logic as ranges endpoints
            var awardedQuery = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                    x.Enquiry_Date.Value >= start &&
                    x.Enquiry_Date.Value <= end &&
                    x.Amount_AED.HasValue &&
                    x.Status != null &&
                    x.Status.Trim().ToUpper() != "TRANSFER" &&  // ✅ ADDED
                    (
                        x.Status.ToUpper().Contains("JOB AWARDED") ||
                        x.Status.ToUpper().Contains("CONFIRM/QUOT") ||
                        x.Status.ToUpper().Contains("CONFIRMED")
                    ) &&
                    !string.IsNullOrWhiteSpace(x.Company)
                );

            var result = await awardedQuery
                .GroupBy(x => x.Company!)
                .Select(g => new
                {
                    Company = g.Key,
                    AwardedCount = g.Count(),
                    AwardedValue = g.Sum(x => x.Amount_AED ?? 0)
                })
                .OrderByDescending(x => x.AwardedValue)
                .ToListAsync();

            return Ok(result);
        }

        // 2. UPDATE GetAwardRanges() helper method (around line 605)
        private List<(string Label, decimal Min, decimal Max, bool IsOpenEnd)> GetAwardRanges()
        {
            // ✅ UPDATED: Changed from 0.1m to 0m
            return new List<(string, decimal, decimal, bool)>
    {
        ("Enqs 0 – 500 AED",              0m,        500m,        false),  // ✅ CHANGED FROM 0.1m
        ("Enqs 500 – 19,999.99 AED",      500m,      19999.99m,   false),
        ("Enqs 20,000 – 49,999.99 AED",   20000m,    49999.99m,   false),
        ("Enqs 50,000 – 99,999.99 AED",   50000m,    99999.99m,   false),
        ("Enqs 100,000 – 249,999.99 AED", 100000m,   249999.99m,  false),
        ("Enqs 250,000 – 499,999.99 AED", 250000m,   499999.99m,  false),
        ("Enqs above 500,000 AED",        500000m,   0m,          true),
    };
        }
        [HttpGet("kpi-enquiries")]
        public async Task<IActionResult> GetKpiEnquiries(
            [FromQuery] int year,
            [FromQuery] int month,
            [FromQuery] string kpiType
        )
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            // ===============================
            // BASE QUERY (COMMON)
            // ===============================
            var query = _db.DashboardRawDataRecords
                .AsNoTracking()
                .Where(x =>
                    x.Enquiry_Date.HasValue &&
                    x.Enquiry_Date.Value >= startDate &&
                    x.Enquiry_Date.Value < endDate &&
                    (x.Status == null || x.Status.Trim().ToUpper() != "TRANSFER")
                );

            // ===============================
            // KPI FILTERING (SINGLE SOURCE)
            // ===============================
            switch (kpiType?.ToUpper())
            {
                case "AWARDED":
                    query = query.Where(x =>
                        x.Status != null &&
                        (
                            x.Status.ToUpper().Contains("JOB AWARDED") ||
                            x.Status.ToUpper().Contains("CONFIRM/QUOT") ||
                            x.Status.ToUpper().Contains("CONFIRMED")
                        )
                    );
                    break;

                case "YET_TO_QUOTE":
                    query = query.Where(x =>
                        (x.Job_No == null || x.Job_No.Trim() == "")
                        &&
                        (x.Quoted == null ||
                         x.Quoted.Trim() == "" ||
                         x.Quoted.Trim().ToLower() == "nan")
                    );
                    break;

                case "FOLLOWUP":
                case "FOLLOW_UP":
                    query = query.Where(x =>
                        x.next_followup.HasValue
                        &&
                        (
                            string.IsNullOrWhiteSpace(x.Status)
                            || x.Status.ToUpper().Contains("BID ENQUIRY")
                            || x.Status.ToUpper().Contains("BID/QUOT")
                            || !(
                                x.Status.ToUpper().Contains("LOST") ||
                                x.Status.ToUpper().Contains("JOB AWARDED") ||
                                x.Status.ToUpper().Contains("CANCEL") ||
                                x.Status.ToUpper().Contains("CONFIRM/QUOT") ||
                                x.Status.ToUpper().Contains("TRANSFER")
                            )
                        )
                    );
                    break;

                case "LOST":
                    query = query.Where(x =>
                        x.Status != null &&
                        x.Status.ToUpper().Contains("LOST")
                    );
                    break;

                case "CANCELLED":
                    query = query.Where(x =>
                        x.Status != null &&
                        x.Status.ToUpper().Contains("CANCEL")
                    );
                    break;

                case "RECEIVED":
                case "ALL":
                default:
                    // RECEIVED = base query only
                    break;
            }

            // ===============================
            // TABLE RESULT
            // ===============================
            var list = await query
                .OrderByDescending(x => x.Enquiry_Date)
                .Select(x => new CompanyEnquiryRowDto
                {
                    Id = x.Id,
                    EnquiryReceivedDate = x.Enquiry_Date,
                    ClientName = x.Client_Name ?? "",
                    FoNumber = x.Quoted ?? "",
                    ContactPerson = x.Contact_Person ?? "",
                    Scope = x.Description ?? x.Brief_Of_Job ?? "",
                    EnquiryValueAed = x.Amount_AED ?? 0,
                    SubmissionDeadline = x.expected_date,
                    Status = x.Status ?? "",
                    MarketingPIC = x.Marketing_In_Charge ?? "",
                    QuotationPIC = x.Person_In_Charge ?? "",  // ✅ NEW FIELD
                    BookNo = x.Book_No ?? "",
                    Client_Type = x.Client_Type ?? "",
                    Country = x.Country ?? "",
                    ContactNumber = x.Contact_Number ?? "",
                    Email = x.Email ?? "",
                    Branch = x.Company ?? ""
                })
                .ToListAsync();

            return Ok(list);
        }


        // GET all handovers for an enquiry
        [HttpGet("company-enquiry/{enquiryId}/handovers")]
        [Authorize]
        public async Task<IActionResult> GetHandovers(long enquiryId)
        {
            var handovers = await _db.EnquiryHandovers
                .Where(h => h.EnquiryId == enquiryId)
                .OrderByDescending(h => h.CreatedAt) // newest first
                .Select(h => new HandoverResponseDto
                {
                    Id = h.Id,
                    EnquiryId = h.EnquiryId,
                    MarketingPIC = h.MarketingPIC,
                    AssignedTo = h.AssignedTo,
                    JobUpdate = h.JobUpdate,
                    CreatedAt = h.CreatedAt
                })
                .ToListAsync();

            return Ok(handovers);
        }

        // POST new handover
        [HttpPost("company-enquiry/{enquiryId}/handover")]
        [Authorize(Roles = "Admin,Manager,Senior Manager")]
        public async Task<IActionResult> AddHandover(long enquiryId, [FromBody] CreateHandoverDto dto)
        {
            var enquiry = await _db.DashboardRawDataRecords.FindAsync(enquiryId);
            if (enquiry == null)
                return NotFound(new { message = "Enquiry not found." });

            // ✅ Store the OLD marketingPIC before overwriting
            var oldMarketingPIC = enquiry.Marketing_In_Charge ?? string.Empty;

            // ✅ Save handover record with old marketingPIC as "from"
            var handover = new EnquiryHandover
            {
                EnquiryId = enquiryId,
                MarketingPIC = oldMarketingPIC,       // who it was assigned FROM
                AssignedTo = dto.AssignedTo.Trim(),    // who it is assigned TO
                JobUpdate = dto.JobUpdate.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _db.EnquiryHandovers.Add(handover);

            // ✅ Update marketingPIC in the enquiry table to the new assignee
            enquiry.Marketing_In_Charge = dto.AssignedTo.Trim();
            await _db.SaveChangesAsync();

            return Ok(new HandoverResponseDto
            {
                Id = handover.Id,
                EnquiryId = handover.EnquiryId,
                MarketingPIC = handover.MarketingPIC,
                AssignedTo = handover.AssignedTo,
                JobUpdate = handover.JobUpdate,
                CreatedAt = handover.CreatedAt,
                Marketing_In_Charge = dto.AssignedTo.Trim()  // ✅ send back new value to Flutter
            });
        }
    }
}