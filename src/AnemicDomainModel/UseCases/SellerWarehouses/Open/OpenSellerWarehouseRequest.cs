using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.Open;

public record OpenSellerWarehouseRequest(long SellerWarehouseId) : IRequest<OpenSellerWarehouseResponse>;