using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransactionsService.Data;
using TransactionsService.Models;
using TransactionsService.Messaging;

namespace TransactionsService.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionsController(AppDbContext db, IKafkaProducer producer, IConfiguration config, ILogger<TransactionsController> logger) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Transaction input, CancellationToken ct)
        {
            if (input.Amount <= 0) return BadRequest("Amount must be positive");
            db.Transactions.Add(input);
            await db.SaveChangesAsync(ct);

            var evt = new TransactionCreatedEvent(input.Id, input.Date, input.Amount * (int)input.Type, (int)input.Type);
            await producer.PublishAsync(config["Kafka:Topics:Transactions"] ?? "transactions.created", evt, ct);

            logger.LogInformation("Transaction created {Id} for {Date}", input.Id, input.Date);
            return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Transaction>> GetById(Guid id, CancellationToken ct)
        {
            var entity = await db.Transactions.FindAsync([id], ct);
            return entity is null ? NotFound() : Ok(entity);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> List([FromQuery] DateOnly? date, CancellationToken ct)
        {
            var q = db.Transactions.AsNoTracking().OrderByDescending(x => x.CreatedAt);
            if (date.HasValue) q = q.Where(x => x.Date == date).OrderBy(x => x.CreatedAt);
            return Ok(await q.ToListAsync(ct));
        }
    }
}
