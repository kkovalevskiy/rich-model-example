using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.SetDropoffPoint;

public record SetDropoffPointRequest(
    long SellerWarehouseId,
    long DropoffPointId) : IRequest<SetDropoffPointResponse>;