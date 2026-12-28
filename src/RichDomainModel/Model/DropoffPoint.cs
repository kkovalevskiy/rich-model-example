using RichDomainModel.Model.Events;
using RichDomainModel.UseCases.DropoffPoints.Create;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public class DropoffPoint
{
    private DropoffPointData _data;
    private static readonly Count MaxConnectedSellerWarehousesCount = Count.From(30);

    private readonly List<IDropoffPointEvent> _events = new();

    public static DropoffPoint Create(CreateDropoffPointRequest request)
    {
        var data = new DropoffPointData()
        {
            DropoffPointId = request.DropoffPointId,
            ConnectedSellerWarehousesCount = Count.Zero
        };

        return new DropoffPoint(data);
    }

    public static DropoffPoint Restore(DropoffPointData data) => new(data);

    private DropoffPoint(DropoffPointData data)
    {
        _data = data;
    }
    
    public DropoffPointId DropoffPointId => _data.DropoffPointId;

    public void VerifyCanConnect(SellerWarehouseId sellerWarehouseId)
    {
        if (CanConnect() == false)
        {
            throw new DomainException(
                $"Can not connect seller warehouse {sellerWarehouseId} since limit {MaxConnectedSellerWarehousesCount} " +
                $"was exceeded");
        }
    }
    
    private bool CanConnect() => _data.ConnectedSellerWarehousesCount < MaxConnectedSellerWarehousesCount;

    public void ConnectSellerWarehouse(SellerWarehouseRequestedConnection request)
    {
        VerifyDropoffPoint(request.DropoffPointCandidate);
        if (CanConnect())
        {
            _data = _data with
            {
                ConnectedSellerWarehousesCount = _data.ConnectedSellerWarehousesCount.Increase()
            };
            _events.Add(new DropoffPointApprovedConnection(request.SellerWarehouseId, DropoffPointId));
        }
        else
        {
            _events.Add(new DropoffPointDeclinedConnection(request.SellerWarehouseId, DropoffPointId));
        }
    }

    public void RemoveSellerWarehouse(SellerWarehouseRequestedDisconnection request)
    {
        VerifyDropoffPoint(request.DropoffPointId);
        // Here is a compromise to reduce aggregate boundaries - we do not validate that seller warehouse was actuall connected
        // to dropoff point, otherwise 
        _data = _data with
        {
            ConnectedSellerWarehousesCount = _data.ConnectedSellerWarehousesCount.Decrease()
        };
    }
    
    public DropoffPointData GetDataToSave() => _data;

    public IReadOnlyCollection<IDropoffPointEvent> TakeEvents()
    {
        var copy = _events.ToArray();
        _events.Clear();
        return copy;
    }

    private void VerifyDropoffPoint(DropoffPointId dropoffPointId)
    {
        if (dropoffPointId != DropoffPointId)
        {
            throw new DomainException($"Unexpected dropoff point id {dropoffPointId}");
        }
    }
}