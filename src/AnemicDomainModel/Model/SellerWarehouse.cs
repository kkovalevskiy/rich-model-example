namespace AnemicDomainModel.Model;

public class SellerWarehouse
{
    public long SellerWarehouseId { get; set; }
    
    public State State { get; set; }
    
    public long? ConnectedDropoffPointId { get; set; }
}