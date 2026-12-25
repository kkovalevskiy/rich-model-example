namespace AnemicDomainModel.Model;

public static class SellerWarehouseRepositoryExtensions
{
    public static async Task<SellerWarehouse> GetById(
        this ISellerWarehouseRepository repository,
        long sellerWarehouseId,
        CancellationToken ct) =>
        await repository.FindById(sellerWarehouseId, ct) ?? throw new DomainException(
            $"Can not find seller warehouse with id {sellerWarehouseId}");
}