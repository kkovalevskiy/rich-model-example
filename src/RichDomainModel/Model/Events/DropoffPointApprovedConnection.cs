using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model.Events;

public record DropoffPointApprovedConnection(SellerWarehouseId SellerWarehouseId, DropoffPointId DropoffPointId) : IDropoffPointEvent;