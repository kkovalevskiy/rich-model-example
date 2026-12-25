using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.Create;

public record CreateSellerWarehouseRequest(long SellerWarehouseId) : 
    IRequest<CreateSellerWarehouseResponse>;