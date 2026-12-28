using AnemicDomainModel.Model;
using Microsoft.EntityFrameworkCore;

namespace AnemicDomainModel.DataAccess.EntityFramework.Repositories;

public class DropoffPointRepository(AnemicDomainModelDbContext dbContext) : IDropoffPointRepository
{
    public Task<DropoffPoint?> FindById(long dropoffPointId) =>
        dbContext.DropoffPoints.FirstOrDefaultAsync(
            dp => dp.DropoffPointId == dropoffPointId);

    public async Task Add(DropoffPoint dropoffPoint)
    {
        await dbContext.DropoffPoints.AddAsync(dropoffPoint);
        await dbContext.SaveChangesAsync();
    }

    public async Task Update(DropoffPoint dropoffPoint)
    {
        dbContext.EnsureTracked(dropoffPoint, nameof(DropoffPoint));
        await dbContext.SaveChangesAsync();
    }
}
