namespace AnemicDomainModel.Model;

public interface ISellerWarehouseRepository
{
    Task<SellerWarehouse?> FindById(long sellerWarehouseId);
    
    Task Add(SellerWarehouse sellerWarehouse);
    
    Task Update(SellerWarehouse sellerWarehouse);
}