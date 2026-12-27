using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public interface ISellerWarehouseRepository
{
    Task<SellerWarehouse?> FindById(SellerWarehouseId sellerWarehouseId);
    
    Task Add(SellerWarehouse sellerWarehouse);
    
    Task Update(SellerWarehouse sellerWarehouse);
}