using API.Infrastructure.Entities;
using API.Infrastructure.Migration;
using API.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Helpers;

public class EntityStorage(ApplicationContext context) : IScopedDependency
{
    public IQueryable<T> Select<T>() where T : class
    {
        try
        {
            return context.Set<T>();
        }
        catch (Exception e)
        {
            Logger.Error("Что-то сломалось при запросе в Postgres", e);
            throw;
        }
    }

    public async Task<int> CreateAsync<T>(T entity) where T : class, IEntity
    {
        try
        {
            context.Set<T>().Add(entity);
            await Commit();

            return entity.Id;
        }
        catch (Exception e)
        {
            Logger.Error("Что-то сломалось при создании записи в Postgres", e);
            throw;
        }
    }

    public async Task<T> CreateEntityAsync<T>(T entity) where T : class
    {
        try
        {
            context.Set<T>().Add(entity);
            await Commit();
            return entity;
        }
        catch (Exception e)
        {
            Logger.Error("Что-то сломалось при создании записи в Postgres", e);
            throw;
        }
    }

    public async Task<T[]> CreateManyEntityAsync<T>(T[] entities) where T : class
    {
        ArgumentNullException.ThrowIfNull(entities);

        try
        {
            context.Set<T>().AddRange(entities);
            await Commit();

            return entities;
        }
        catch (Exception exception)
        {
            Logger.Error($"Ошибка при сохранении сущностей {typeof(T).Name} в PostgreSQL", exception);
            throw;
        }
    }

    public async Task UpdateAsync<T>(T entity)
        where T : class
    {
        try
        {
            context.Set<T>().Update(entity);
            await Commit();
        }
        catch (Exception e)
        {
            Logger.Error("Что-то сломалось при обновлении записи в Postgres", e);
            throw;
        }
    }

    public async Task DeleteAsync<T>(T entity)
        where T : class
    {
        try
        {
            context.Set<T>().Remove(entity);
            await Commit();
        }
        catch (Exception e)
        {
            Logger.Error("Что-то сломалось при удалении записи из Postgres", e);
            throw;
        }
    }


    private Task Commit()
    {
        var creationTime = DateTimeOffset.UtcNow;
        var newEntities = context.ChangeTracker.Entries<IEntity>()
            .Where(entry => entry.State == EntityState.Added && entry.Entity.CreationTime == default);

        foreach (var entry in newEntities)
            entry.Entity.CreationTime = creationTime;

        return context.SaveChangesAsync();
    }
}
