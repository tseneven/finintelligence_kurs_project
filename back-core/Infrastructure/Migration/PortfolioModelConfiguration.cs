using API.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Migration;

internal static class PortfolioModelConfiguration
{
    internal static void Configure(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(x => x.Email).IsUnique();

        var portfolio = model.Entity<Portfolio>();
        portfolio.ToTable("portfolios");
        portfolio.HasOne(x => x.User).WithMany(x => x.Portfolios)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        var holding = model.Entity<Holding>();
        holding.ToTable("holdings");
        holding.HasOne(x => x.Portfolio).WithMany(x => x.Holdings)
            .HasForeignKey(x => x.PortfolioId).OnDelete(DeleteBehavior.Cascade);

        var operation = model.Entity<Operation>();
        operation.ToTable("operations");
        operation.HasOne(x => x.Portfolio).WithMany(x => x.Operations)
            .HasForeignKey(x => x.PortfolioId).OnDelete(DeleteBehavior.Cascade);
        operation.HasOne(x => x.Holding).WithMany(x => x.Operations)
            .HasForeignKey(x => x.HoldingId).OnDelete(DeleteBehavior.SetNull);

        foreach (var entity in model.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                if (entity.ClrType != typeof(User)) property.SetColumnName(Snake(property.Name));
                var type = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (type == typeof(decimal)) { property.SetPrecision(28); property.SetScale(9); }
                if (type == typeof(DateTimeOffset)) property.SetColumnType("timestamp with time zone");
                if (type == typeof(string) && property.Name.EndsWith("Currency")) property.SetMaxLength(3);
            }
        }
    }

    private static string Snake(string text) => string.Concat(text.Select((c, i) =>
        char.IsUpper(c) && i > 0 ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));
}
