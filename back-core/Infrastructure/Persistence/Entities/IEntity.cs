namespace API.Infrastructure.Persistence.Entities;

public interface IEntity
{
    int Id { get; set; }
    DateTimeOffset CreationTime { get; set; }
}