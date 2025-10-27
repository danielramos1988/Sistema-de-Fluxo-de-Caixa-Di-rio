using Microsoft.EntityFrameworkCore;
using DailySummaryService.Models;

namespace DailySummaryService.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<DailySummary> Summaries => Set<DailySummary>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DailySummary>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Total).HasColumnType("numeric(18,2)");
                e.HasIndex(x => x.Date).IsUnique(false);
            });
        }
    }
}
