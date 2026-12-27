using MediatR;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.UseCases.SellerWarehouses.Open;

public record OpenSellerWarehouseRequest(SellerWarehouseId SellerWarehouseId) : IRequest<OpenSellerWarehouseResponse>;