using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Data;
using Plasma_Apis.DTO_Models;
using Plasma_Apis.Models;
using System;
using static Plasma_Apis.DTO_Models.PlanningDto;

[Route("api/[controller]")]
[ApiController]
public class SectorController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public SectorController(ApplicationDbContext context)
    {
        _db = context;
    }

    // GET: api/sectors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sector>>> GetSectors()
    {
        return await _db.Sectors.ToListAsync();
    }

    // POST: api/sectors
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Sector>> PostSector(Sector sector)
    {
        _db.Sectors.Add(sector);
        await _db  .SaveChangesAsync();
        return CreatedAtAction(nameof(GetSectors), new { id = sector.Id }, sector);
    }
}
