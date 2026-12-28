using AnemicDomainModel.Model;

namespace AnemicDomainModel.DataAccess.EntityFramework.Repositories;

internal static class ChangeTrackerExtensions
{
    public static void EnsureTracked<TEntity>(
        this AnemicDomainModelDbContext dbContext,
        TEntity entity,
        string entityName)
        where TEntity : class
    {
        var isTracked = dbContext.ChangeTracker
            .Entries<TEntity>()
            .Any(entry => ReferenceEquals(entry.Entity, entity));

        if (!isTracked)
        {
            throw new DomainException(
                $"{entityName} must be loaded through the repository in the same scope before update");
        }
    }
}
