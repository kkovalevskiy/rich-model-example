using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public record DropoffPointData
{
    public required DropoffPointId DropoffPointId { get; init; }
    
    public required Count ConnectedSellerWarehousesCount { get; init; }
}