using MediatR;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model.Events;

public interface ISellerWarehouseEvent : IRequest
{
    SellerWarehouseId SellerWarehouseId { get; }
}