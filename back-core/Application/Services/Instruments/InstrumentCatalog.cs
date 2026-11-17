using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Entities;
using API.Infrastructure.Migration;
using Microsoft.EntityFrameworkCore;

namespace API.Application.Services.Instruments;

public class InstrumentCatalog(ApplicationContext db) : IScopedDependency
{
    public async Task<Instrument> EnsureAsync(string providerUid, string ticker, string name,
        InstrumentKind kind, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(providerUid)) throw new ArgumentException("Не указан идентификатор инструмента.");
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO instruments
                (provider_uid, ticker, name, class_code, kind, price_unit, is_metadata_complete, synced_at)
            VALUES ({providerUid}, {ticker}, {name}, '', {(int)kind}, {(int)PriceUnit.Currency}, FALSE, {DateTimeOffset.UtcNow})
            ON CONFLICT (provider_uid) DO NOTHING
            """, cancellationToken);
        return await db.Instruments.AsNoTracking().SingleAsync(x => x.ProviderUid == providerUid, cancellationToken);
    }

    public async Task<Instrument> UpsertMetadataAsync(Instrument item, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(item.ProviderUid)) throw new ArgumentException("Не указан идентификатор инструмента.");
        if (string.IsNullOrWhiteSpace(item.Name)) throw new ArgumentException("Не указано название инструмента.");
        if (!item.IsMetadataComplete) throw new ArgumentException("Необходимы полные сведения об инструменте.");
        var currency = item.Currency?.ToUpperInvariant();
        var nominalCurrency = item.NominalCurrency?.ToUpperInvariant();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO instruments
                (provider_uid, position_uid, asset_uid, figi, isin, ticker, class_code, name,
                 kind, currency, lot_size, nominal, nominal_currency, price_unit, is_metadata_complete, synced_at)
            VALUES
                ({item.ProviderUid}, {item.PositionUid}, {item.AssetUid}, {item.Figi}, {item.Isin},
                 {item.Ticker}, {item.ClassCode}, {item.Name}, {(int)item.Kind}, {currency}, {item.LotSize},
                 {item.Nominal}, {nominalCurrency}, {(int)item.PriceUnit}, TRUE, {item.SyncedAt})
            ON CONFLICT (provider_uid) DO UPDATE SET
                position_uid = EXCLUDED.position_uid, asset_uid = EXCLUDED.asset_uid,
                figi = EXCLUDED.figi, isin = EXCLUDED.isin, ticker = EXCLUDED.ticker,
                class_code = EXCLUDED.class_code, name = EXCLUDED.name, kind = EXCLUDED.kind,
                currency = EXCLUDED.currency, lot_size = EXCLUDED.lot_size,
                nominal = EXCLUDED.nominal, nominal_currency = EXCLUDED.nominal_currency,
                price_unit = EXCLUDED.price_unit, is_metadata_complete = TRUE, synced_at = EXCLUDED.synced_at
            WHERE NOT instruments.is_metadata_complete OR instruments.synced_at <= EXCLUDED.synced_at
            """, cancellationToken);
        return await db.Instruments.AsNoTracking().SingleAsync(x => x.ProviderUid == item.ProviderUid, cancellationToken);
    }
}
