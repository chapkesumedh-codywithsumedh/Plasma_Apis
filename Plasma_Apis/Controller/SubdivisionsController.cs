using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Data;
using Plasma_Apis.Models;
using System;

[Route("api/[controller]")]
[ApiController]
public class SubDivisionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SubDivisionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/subdivisions
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SubDivision>>> GetSubDivisions()
    {
        return await _context.SubDivisions.ToListAsync();
    }

    // POST: api/subdivisions
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SubDivision>> PostSubDivision(SubDivision subDivision)
    {
        _context.SubDivisions.Add(subDivision);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetSubDivisions), new { id = subDivision.Id }, subDivision);
    }
}
