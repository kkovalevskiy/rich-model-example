using MediatR;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.UseCases.SellerWarehouses.Close;

public record CloseSellerWarehouseRequest(SellerWarehouseId SellerWarehouseId) : IRequest<CloseSellerWarehouseResponse>;