using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Data;
using Plasma_Apis.DTO_Models;
using Plasma_Apis.Models;
using System;



[Route("api/[controller]")]
[ApiController]
public class ActivitySubTypesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ActivitySubTypesController(ApplicationDbContext context)
    {
        _db = context;
    }

    // GET: api/activitysubtypes?activityTypeId={activityTypeId}
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActvitySubtype>>> GetActivitySubTypes(int? activityTypeId)
    {
        // If activityTypeId is provided, filter the subtypes by activityTypeId
        if (activityTypeId.HasValue)
        {
            var subtypes = await _db.ActivitySubTypes
                                     .Where(s => s.ActivityTypeId == activityTypeId)
                                     .ToListAsync();

            return Ok(subtypes);
        }

        // Otherwise, return all subtypes
        return await _db.ActivitySubTypes.ToListAsync();
    }

    // POST: api/activitysubtypes
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ActivitySubTypeDto>> PostActivitySubType(ActivitySubTypeDto activitySubTypeDto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(activitySubTypeDto.Name))
        {
            return BadRequest(new ProblemDetails { Title = "Activity SubType name is required." });
        }

        // Ensure the related ActivityType exists
        var activityType = await _db.ActivityTypes.FindAsync(activitySubTypeDto.ActivityTypeId);
        if (activityType == null)
        {
            return NotFound(new ProblemDetails { Title = $"Activity Type with ID {activitySubTypeDto.ActivityTypeId} not found." });
        }

        // Create the new ActivitySubType
        var activitySubType = new ActvitySubtype
        {
            Name = activitySubTypeDto.Name,
            ActivityTypeId = activitySubTypeDto.ActivityTypeId
        };

        // Add and save to the database
        _db.ActivitySubTypes.Add(activitySubType);
        await _db.SaveChangesAsync();

        // Return the created ActivitySubType
        return CreatedAtAction(nameof(PostActivitySubType), new { id = activitySubType.Id }, activitySubType);
    }
}
