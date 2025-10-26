using Microsoft.EntityFrameworkCore;
using InvestiWise.Api.Models;

namespace InvestiWise.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<User> Users => Set<User>();
    public DbSet<InvestorProfile> InvestorProfiles => Set<InvestorProfile>();
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<PortfolioAllocation> PortfolioAllocations => Set<PortfolioAllocation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<User>(b =>
        {
            b.HasIndex(u => u.Email).IsUnique();
            b.HasIndex(u => u.NationalId).IsUnique();
            b.Property(u => u.Email).HasMaxLength(256).IsRequired();
            b.Property(u => u.FullName).HasMaxLength(200).IsRequired();
            b.Property(u => u.NationalId).HasMaxLength(20).IsRequired();
            b.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
        });
         modelBuilder.Entity<InvestorProfile>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.RiskTolerance).HasMaxLength(10).IsRequired();   // Low/Med/High
            b.Property(p => p.LiquidityNeed).HasMaxLength(10).IsRequired();   // Low/Medium/High
            b.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // ------- Portfolio -------
        modelBuilder.Entity<Portfolio>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.RiskLevel).HasMaxLength(16).IsRequired();       // Low/Med/High
            b.Property(p => p.Commentary).HasMaxLength(2000);
            b.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // קשר למשתמש (אם יש UserId; אם אין — אפשר להסיר)
            b.HasOne<User>()
             .WithMany()
             .HasForeignKey(p => p.UserId)
             .OnDelete(DeleteBehavior.Restrict);

            // 1..* הקצאות
            b.HasMany(p => p.Allocations)
             .WithOne(a => a.Portfolio)
             .HasForeignKey(a => a.PortfolioId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ------- PortfolioAllocation -------
        modelBuilder.Entity<PortfolioAllocation>(b =>
        {
            b.HasKey(a => a.Id);
            b.Property(a => a.AssetClass).HasMaxLength(32).IsRequired();      // Equity/Bond/Cash/Gold
            b.Property(a => a.Percent).HasColumnType("decimal(5,2)").IsRequired();
        });
    
    
    }
}
