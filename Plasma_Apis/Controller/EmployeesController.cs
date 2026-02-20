using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Data;
using Plasma_Apis.DTO_Models;
using Plasma_Apis.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public EmployeesController(ApplicationDbContext context)
    {
        _context = context;
    }


    [AllowAnonymous]   // ✅ ADD THIS
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetEmployees()
    {
        var employees = await _context.Employees
     .Include(e => e.Department)
     .Select(e => new
     {
         e.Id,
         e.Name,
         e.DepartmentId,
         DepartmentName = e.Department.Name
     })
     .ToListAsync();


        return Ok(employees);
    }


    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> PostEmployee(CreateEmployeeDto dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || dto.DepartmentId == 0)
            return BadRequest(new { message = "Name and DepartmentId are required." });

        var department = await _context.Departments.FindAsync(dto.DepartmentId);
        if (department == null)
            return BadRequest(new { message = "Invalid DepartmentId." });

        var employee = new Employee
        {
            Name = dto.Name,
            DepartmentId = dto.DepartmentId
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        // Return enriched EmployeeDto
        var result = new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            DepartmentId = employee.DepartmentId,
            DepartmentName = department.Name,
         
        };

        return CreatedAtAction(nameof(GetEmployees), new { id = employee.Id }, result);
    }



    // DELETE: api/employees/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound(new { message = "Employee not found" });

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Employee deactivated successfully" });
    }



    [HttpPut("{id}")]
    public async Task<IActionResult> PutEmployee(int id, CreateEmployeeDto dto)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();

        var department = await _context.Departments.FindAsync(dto.DepartmentId);
        if (department == null) return BadRequest(new { message = "Invalid DepartmentId." });

        employee.Name = dto.Name;
        employee.DepartmentId = dto.DepartmentId;

        await _context.SaveChangesAsync();
        return NoContent();
    }


}

