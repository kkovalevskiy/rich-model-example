namespace AnemicDomainModel.Model;

public interface ISellerWarehouseRepository
{
    Task<SellerWarehouse?> FindById(long sellerWarehouseId, CancellationToken cancellationToken);
    
    Task Add(SellerWarehouse sellerWarehouse, CancellationToken ct);
    
    Task Update(SellerWarehouse sellerWarehouse, CancellationToken ct);
}