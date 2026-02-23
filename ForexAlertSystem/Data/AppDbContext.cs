// AppDbContext is the EF Core bridge between C# classes and PostgreSQL tables.
// It reads our entity classes and manages the database schema automatically.
using ForexAlertSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForexAlertSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // These two properties represent our two database tables
    public DbSet<ForexPriceTick> PriceTicks => Set<ForexPriceTick>();
    public DbSet<SubscriptionAudit> SubscriptionAudits => Set<SubscriptionAudit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Map to exact table names as specified in problem statement
        modelBuilder.Entity<ForexPriceTick>().ToTable("price_ticks");
        modelBuilder.Entity<SubscriptionAudit>().ToTable("subscription_audits");

        // Index on Symbol + Ts for fast price history queries
        modelBuilder.Entity<ForexPriceTick>()
            .HasIndex(x => new { x.Symbol, x.Ts });
    }
}