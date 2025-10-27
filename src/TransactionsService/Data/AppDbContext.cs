using Microsoft.EntityFrameworkCore;
using TransactionsService.Models;

namespace TransactionsService.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Amount).HasColumnType("numeric(18,2)");
                e.Property(x => x.Date).HasConversion(
                    v => v.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
                    v => DateOnly.FromDateTime(DateTime.SpecifyKind(v, DateTimeKind.Utc))
                );
                e.HasIndex(x => x.Date);
                e.HasIndex(x => x.CreatedAt);
            });
        }
    }
}
