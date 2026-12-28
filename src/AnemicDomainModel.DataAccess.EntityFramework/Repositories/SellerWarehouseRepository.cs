using AnemicDomainModel.Model;
using Microsoft.EntityFrameworkCore;

namespace AnemicDomainModel.DataAccess.EntityFramework.Repositories;

public class SellerWarehouseRepository(AnemicDomainModelDbContext dbContext) : ISellerWarehouseRepository
{
    public Task<SellerWarehouse?> FindById(long sellerWarehouseId) =>
        dbContext.SellerWarehouses.FirstOrDefaultAsync(
            sw => sw.SellerWarehouseId == sellerWarehouseId);

    public async Task Add(SellerWarehouse sellerWarehouse)
    {
        await dbContext.SellerWarehouses.AddAsync(sellerWarehouse);
        await dbContext.SaveChangesAsync();
    }

    public async Task Update(SellerWarehouse sellerWarehouse)
    {
        dbContext.EnsureTracked(sellerWarehouse, nameof(SellerWarehouse));
        await dbContext.SaveChangesAsync();
    }
}
