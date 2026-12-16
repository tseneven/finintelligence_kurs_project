using System.ComponentModel.DataAnnotations.Schema;

namespace API.Infrastructure.Persistence.Entities;

public abstract class StandardEntity : IEntity
{
    public abstract int Id { get; set; }

    [Column("creation_time")]
    public DateTimeOffset CreationTime { get; set; }
}