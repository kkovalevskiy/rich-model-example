using Microsoft.EntityFrameworkCore;
using RichDomainModel.Model;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.DataAccess.EntityFramework.Repositories;

public class SellerWarehouseRepository(RichDomainModelDbContext dbContext) : ISellerWarehouseRepository
{
    public async Task<SellerWarehouse?> FindById(SellerWarehouseId sellerWarehouseId)
    {
        var data = await dbContext.SellerWarehouses.FirstOrDefaultAsync(
            sw => sw.SellerWarehouseId == sellerWarehouseId);

        return data is null
            ? null
            : SellerWarehouse.Restore(data, dbContext.Entry(data).GetChangeDropoffPointProcessData());
    }

    public async Task Add(SellerWarehouse sellerWarehouse)
    {
        var data = sellerWarehouse.GetDataToSave();
        await dbContext.SellerWarehouses.AddAsync(data);

        var entry = dbContext.Entry(data);
        entry.SetChangeDropoffPointProcessData(sellerWarehouse.GetChangeDropoffPointProcessDataToSave());

        DomainEventOutbox.Add(dbContext, sellerWarehouse.TakeEvents());
        await dbContext.SaveChangesAsync();
    }

    public async Task Update(SellerWarehouse sellerWarehouse)
    {
        var data = sellerWarehouse.GetDataToSave();
        var entry = dbContext.EnsureTracked<SellerWarehouseData, SellerWarehouseId>(
            data.SellerWarehouseId,
            sw => sw.SellerWarehouseId,
            nameof(SellerWarehouse));

        entry.CurrentValues.SetValues(data);
        entry.SetChangeDropoffPointProcessData(sellerWarehouse.GetChangeDropoffPointProcessDataToSave());

        DomainEventOutbox.Add(dbContext, sellerWarehouse.TakeEvents());
        await dbContext.SaveChangesAsync();
    }
}
