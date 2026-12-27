using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public static class SellerWarehouseRepositoryExtensions
{
    public static async Task<SellerWarehouse> GetById(
        this ISellerWarehouseRepository repository,
        SellerWarehouseId sellerWarehouseId) =>
        await repository.FindById(sellerWarehouseId) ?? throw new DomainException(
            $"Can not find seller warehouse with id {sellerWarehouseId}");
}