using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RichDomainModel.Model;

namespace RichDomainModel.DataAccess.EntityFramework.Repositories;

internal static class ChangeTrackerExtensions
{
    public static EntityEntry<TEntity> EnsureTracked<TEntity, TKey>(
        this RichDomainModelDbContext dbContext,
        TKey key,
        Func<TEntity, TKey> keySelector,
        string entityName)
        where TEntity : class
    {
        var entry = dbContext.ChangeTracker
            .Entries<TEntity>()
            .SingleOrDefault(entry => EqualityComparer<TKey>.Default.Equals(keySelector(entry.Entity), key));

        return entry ?? throw new DomainException(
            $"{entityName} must be loaded through the repository in the same scope before update");
    }
}
