using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Data;
using Plasma_Apis.Models;

[Route("api/[controller]")]
[ApiController]
public class DepartmentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DepartmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/departments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
    {
        try
        {
            var departments = await _context.Departments.ToListAsync();
            if (departments == null || !departments.Any())
            {
                return NotFound(new { message = "No departments found." });
            }
            return Ok(departments);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching departments.", details = ex.Message });
        }
    }

    // POST: api/departments
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Department>> PostDepartment(Department department)
    {
        // Validate department name
        if (string.IsNullOrWhiteSpace(department.Name))
        {
            return BadRequest(new { message = "Department name is required." });
        }

        try
        {
            // Check if department already exists
            var existingDepartment = await _context.Departments
                                                    .FirstOrDefaultAsync(d => d.Name.ToLower() == department.Name.ToLower());

            if (existingDepartment != null)
            {
                return Conflict(new { message = "Department already exists." });
            }

            // Add new department to the context
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            // Return the created department with a 201 status code
            return CreatedAtAction(nameof(GetDepartments), new { id = department.Id }, department);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the department.", details = ex.Message });
        }
    }
}
