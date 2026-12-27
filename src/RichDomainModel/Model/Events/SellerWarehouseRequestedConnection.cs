using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model.Events;

public record SellerWarehouseRequestedConnection(SellerWarehouseId SellerWarehouseId, DropoffPointId DropoffPointCandidate) : ISellerWarehouseEvent;