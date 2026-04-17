using Microsoft.EntityFrameworkCore;
using ForexApi.Models;

namespace ForexApi.Data
{
    /// <summary>
    /// Entity Framework Core database context for the Forex application.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<ExchangeRate> Rates => Set<ExchangeRate>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExchangeRate>().HasKey(r => r.Id);
        }
    }
}
