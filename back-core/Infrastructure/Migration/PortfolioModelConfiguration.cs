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

        model.Entity<PortfolioPosition>()
            .HasOne(x => x.Portfolio)
            .WithMany(x => x.PortfolioPositions)
            .HasForeignKey(x => x.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<Operation>()
            .HasOne(x => x.Portfolio)
            .WithMany(x => x.Operations)
            .HasForeignKey(x => x.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<Operation>()
            .HasOne(x => x.Holding)
            .WithMany(x => x.Operations)
            .HasForeignKey(x => x.HoldingId)
            .OnDelete(DeleteBehavior.SetNull);
        
        model.Entity<RefreshToken>()
            .HasOne(token => token.User)
            .WithMany()
            .HasForeignKey(token => token.UserId);
    }
}
