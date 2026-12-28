using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public record ChangeDropoffPointProcessData
{
    public required SellerWarehouseId SellerWarehouseId { get; init; }
    
    public required DropoffPointId NewDropoffPointId { get; init; }
    
    public required DropoffPointId? OldDropoffPointId { get; init; }
}