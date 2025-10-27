using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailySummaryService.Data;
using DailySummaryService.Models;

namespace DailySummaryService.Controllers
{
    [ApiController]
    [Route("api/summaries")]
    public class SummariesController(AppDbContext db) : ControllerBase
    {
        [HttpGet("{date}")]
        public async Task<ActionResult<DailySummary>> GetByDate(string date, CancellationToken ct)
        {
            if (!DateOnly.TryParse(date, out var d)) return BadRequest("Invalid date format. Use yyyy-MM-dd");
            var s = await db.Summaries.AsNoTracking().FirstOrDefaultAsync(x => x.Date == d, ct);
            return s is null ? NotFound() : Ok(s);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DailySummary>>> List([FromQuery] int page = 1, [FromQuery] int size = 50, CancellationToken ct = default)
        {
            page = Math.Max(1, page);
            size = Math.Clamp(size, 1, 200);
            var q = db.Summaries.AsNoTracking().OrderByDescending(x => x.Date);
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(ct);
            return Ok(items);
        }
    }
}
