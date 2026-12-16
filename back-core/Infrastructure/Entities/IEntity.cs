namespace API.Infrastructure.Entities;

public interface IEntity
{
    int Id { get; set; }
    DateTimeOffset CreationTime { get; set; }
}