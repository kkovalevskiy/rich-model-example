using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model.Events;

public record DropoffPointDeclinedConnection(SellerWarehouseId SellerWarehouseId, DropoffPointId DropoffPointId) : IDropoffPointEvent;