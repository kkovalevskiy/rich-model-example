using Microsoft.EntityFrameworkCore;
using RichDomainModel.Model;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.DataAccess.EntityFramework.Repositories;

public class DropoffPointRepository(RichDomainModelDbContext dbContext) : IDropoffPointRepository
{
    public async Task<DropoffPoint?> FindById(DropoffPointId dropoffPointId)
    {
        var data = await dbContext.DropoffPoints.FirstOrDefaultAsync(
            dp => dp.DropoffPointId == dropoffPointId);

        return data is null ? null : DropoffPoint.Restore(data);
    }

    public async Task Add(DropoffPoint dropoffPoint)
    {
        await dbContext.DropoffPoints.AddAsync(dropoffPoint.GetDataToSave());
        DomainEventOutbox.Add(dbContext, dropoffPoint.TakeEvents());
        await dbContext.SaveChangesAsync();
    }

    public async Task Update(DropoffPoint dropoffPoint)
    {
        var data = dropoffPoint.GetDataToSave();
        var entry = dbContext.EnsureTracked<DropoffPointData, DropoffPointId>(
            data.DropoffPointId,
            dp => dp.DropoffPointId,
            nameof(DropoffPoint));

        entry.CurrentValues.SetValues(data);

        DomainEventOutbox.Add(dbContext, dropoffPoint.TakeEvents());
        await dbContext.SaveChangesAsync();
    }
}
