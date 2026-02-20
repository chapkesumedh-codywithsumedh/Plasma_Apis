using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Data;
using Plasma_Apis.DTO_Models;
using Plasma_Apis.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Plasma_Apis.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivityController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ActivityController(ApplicationDbContext context)
        {
            _db = context;
        }

        // GET: api/ActivityTypes
        [HttpGet]
        public IActionResult GetActivityTypes()
        {
            var types = _db.ActivityTypes
                .Select(a => new ActivityTypeDto
                {
                    Id = a.Id,
                    Name = a.Name
                })
                .ToList();

            return Ok(types);
        }

        // POST: api/ActivityTypes
        [HttpPost]
        public async Task<ActionResult<ActivityTypeDto>> PostActivityType(ActivityTypeDto activityTypeDto)
        {
            // Validate incoming data (e.g., check if name is provided)
            if (string.IsNullOrWhiteSpace(activityTypeDto.Name))
            {
                return BadRequest(new ProblemDetails { Title = "Activity Type name is required." });
            }

            // Map DTO to model
            var activityType = new ActivityType
            {
                Name = activityTypeDto.Name
            };

            // Add the new ActivityType to the database
            _db.ActivityTypes.Add(activityType);
            await _db.SaveChangesAsync();

            // Return the newly created ActivityType in the response
            return CreatedAtAction(nameof(GetActivityTypes), new { id = activityType.Id }, new ActivityTypeDto
            {
                Id = activityType.Id,
                Name = activityType.Name
            });
        }
    }
}
