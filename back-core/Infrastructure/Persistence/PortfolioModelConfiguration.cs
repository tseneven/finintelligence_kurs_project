using API.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence;

internal static class PortfolioModelConfiguration
{
    internal static void Configure(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(x => x.Email).IsUnique();

        model.Entity<Portfolio>()
            .HasOne(x => x.User)
            .WithMany(x => x.Portfolios)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<Portfolio>()
            .HasIndex(x => new { x.UserId, x.BrokerAccountId })
            .IsUnique();

        model.Entity<PortfolioSnapshot>()
            .HasOne(x => x.Portfolio)
            .WithMany(x => x.Snapshots)
            .HasForeignKey(x => x.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<PortfolioSnapshot>()
            .HasIndex(x => new { x.PortfolioId, x.CreationTime, x.Id })
            .IsDescending(false, true, true);

        model.Entity<Holdings>()
            .HasOne(x => x.Snapshot)
            .WithMany(x => x.Positions)
            .HasForeignKey(x => x.SnapshotId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<Operation>()
            .HasOne(x => x.Portfolio)
            .WithMany(x => x.Operations)
            .HasForeignKey(x => x.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<RefreshToken>()
            .HasOne(token => token.User)
            .WithMany()
            .HasForeignKey(token => token.UserId);

        model.Entity<AssetInstrument>().HasIndex(x => x.InstrumentUid).IsUnique();
        model.Entity<AssetInstrument>().HasIndex(x => x.Figi).IsUnique();

        model.Entity<AssetPayout>()
            .HasOne(x => x.AssetInstrument)
            .WithMany()
            .HasForeignKey(x => x.AssetInstrumentId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<AssetPayout>()
            .HasIndex(x => new { x.AssetInstrumentId })
            .IsUnique();

        model.Entity<AssetCouponPeriod>()
            .HasOne(x => x.AssetInstrument)
            .WithMany()
            .HasForeignKey(x => x.AssetInstrumentId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<AssetCouponPeriod>()
            .HasIndex(x => new { x.AssetInstrumentId, x.StartDate })
            .IsUnique();

        model.Entity<AssetCouponPeriod>()
            .ToTable(table => table.HasCheckConstraint(
                "ck_asset_coupon_period_dates", "start_date <= end_date"));
    }
}
