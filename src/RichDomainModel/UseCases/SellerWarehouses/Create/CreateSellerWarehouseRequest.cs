using MediatR;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.UseCases.SellerWarehouses.Create;

public record CreateSellerWarehouseRequest(SellerWarehouseId SellerWarehouseId) : 
    IRequest<CreateSellerWarehouseResponse>;