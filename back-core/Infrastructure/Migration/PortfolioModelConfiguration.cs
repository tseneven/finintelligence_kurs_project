using API.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Migration;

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
            .HasIndex(x => new { x.UserId, x.BrokerAccountId });

        model.Entity<PortfolioSnapshot>()
            .HasOne(x => x.Portfolio)
            .WithMany(x => x.Snapshots)
            .HasForeignKey(x => x.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<PortfolioSnapshot>()
            .HasIndex(x => new { x.PortfolioId, x.CreationTime, x.Id })
            .IsDescending(false, true, true);

        model.Entity<PortfolioPosition>()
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
    }
}
