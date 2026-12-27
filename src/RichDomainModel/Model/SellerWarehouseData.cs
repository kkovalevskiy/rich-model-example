using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public record SellerWarehouseData
{
    public required SellerWarehouseId SellerWarehouseId { get; init; }
    
    public required State State { get; init; }
    
    public required DropoffPointId? ConnectedDropoffPointId { get; init; }
}