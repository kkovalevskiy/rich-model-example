using MediatR;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.UseCases.SellerWarehouses.SetDropoffPoint;

public record SetDropoffPointRequest(
    SellerWarehouseId SellerWarehouseId,
    DropoffPointId DropoffPointId) : IRequest<SetDropoffPointResponse>;