using System.ComponentModel.DataAnnotations.Schema;

namespace API.Infrastructure.Persistence.Entities;

[Table("asset_instruments")]
public class AssetInstrument : StandardEntity
{
    [Column("id")]
    public override int Id { get; set; }

    [Column("figi")]
    public string? Figi { get; set; }

    [Column("instrument_uid")]
    public Guid InstrumentUid { get; set; }

    [Column("name")]
    public string? Name { get; set; }
}
