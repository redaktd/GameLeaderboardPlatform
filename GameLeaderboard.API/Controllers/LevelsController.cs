using GameLeaderboard.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameLeaderboard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LevelsController : ControllerBase
{
    private readonly AppDbContext _db;

    public LevelsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var levels = await _db.Levels
            .OrderBy(l => l.OrderIndex)
            .Select(l => new { l.Id, l.Name })
            .ToListAsync();

        return Ok(levels);
    }
}