using API.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence;

public class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<PortfolioSnapshot> PortfolioSnapshots => Set<PortfolioSnapshot>();
    public DbSet<Holdings> PortfolioPosition => Set<Holdings>();
    public DbSet<Operation> Operations => Set<Operation>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<RevokedToken> RevokedTokens => Set<RevokedToken>();
    public DbSet<AssetInstrument> AssetInstruments => Set<AssetInstrument>();
    public DbSet<AssetPayout> AssetPayouts => Set<AssetPayout>();
    public DbSet<AssetCouponPeriod> AssetCouponPeriods => Set<AssetCouponPeriod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        PortfolioModelConfiguration.Configure(modelBuilder);
    }
}
