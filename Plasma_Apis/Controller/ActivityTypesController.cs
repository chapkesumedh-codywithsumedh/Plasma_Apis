using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Data;
using Plasma_Apis.DTO_Models;

[ApiController]
[Route("api/[controller]")]
public class ActivityTypesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ActivityTypesController(ApplicationDbContext context)
    {
        _db = context;
    }

    // GET: api/activitytypes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityTypeDto>>> GetActivityTypes()
    {
        var types = await _db.ActivityTypes
            .Include(a => a.ActivitySubTypes) // Include related ActivitySubTypes
            .Select(a => new ActivityTypeDto
            {
                Id = a.Id,
                Name = a.Name,
                ActivitySubTypes = a.ActivitySubTypes.Select(s => new ActivitySubTypeDto
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList()
            })
            .ToListAsync();

        return Ok(types);
    }
    [HttpPost("submitSelectedActivities")]
    public async Task<ActionResult> SubmitSelectedActivities(
       [FromBody] List<ActivitySelectionDto> selected)
    {
        if (selected is null || selected.Count == 0)
            return BadRequest(new ProblemDetails { Title = "No activities submitted." });

        // Validate activity types exist
        var typeIds = selected.Select(s => s.ActivityTypeId).Distinct().ToList();
        var existingTypes = await _db.ActivityTypes
            .Where(t => typeIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync();

        var missingTypeIds = typeIds.Except(existingTypes).ToList();
        if (missingTypeIds.Any())
            return NotFound(new ProblemDetails { Title = $"ActivityType(s) not found: {string.Join(", ", missingTypeIds)}" });

        // Validate subtypes per type
        foreach (var sel in selected)
        {
            if (sel.SubTypeIds.Count == 0) continue;

            var validSubIds = await _db.ActivitySubTypes
                .Where(st => st.ActivityTypeId == sel.ActivityTypeId && sel.SubTypeIds.Contains(st.Id))
                .Select(st => st.Id)
                .ToListAsync();

            var missingSubs = sel.SubTypeIds.Except(validSubIds).ToList();
            if (missingSubs.Any())
                return NotFound(new ProblemDetails
                {
                    Title = $"Invalid SubType(s) for ActivityType {sel.ActivityTypeId}: {string.Join(", ", missingSubs)}"
                });
        }

        // TODO: persist if needed

        return Ok(new { message = "Selected activities validated successfully." });
    }


}
