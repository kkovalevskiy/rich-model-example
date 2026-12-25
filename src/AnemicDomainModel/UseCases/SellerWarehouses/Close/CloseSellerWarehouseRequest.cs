using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.Close;

public record CloseSellerWarehouseRequest(long SellerWarehouseId) : IRequest<CloseSellerWarehouseResponse>;