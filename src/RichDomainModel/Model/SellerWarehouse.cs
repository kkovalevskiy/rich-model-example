using RichDomainModel.Model.Events;
using RichDomainModel.UseCases.SellerWarehouses.Close;
using RichDomainModel.UseCases.SellerWarehouses.Create;
using RichDomainModel.UseCases.SellerWarehouses.Open;
using RichDomainModel.UseCases.SellerWarehouses.SetDropoffPoint;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public class SellerWarehouse
{
    private SellerWarehouseData _sellerWarehouseData;
    private ChangeDropoffPointProcessData? _changeDropoffPointProcess;

    private static readonly Dictionary<State, HashSet<State>> AllowedStateTransitions = new()
    {
        { State.Created, [State.Open, State.Closed] },
        { State.Open, [State.Closed] }
    };

    private readonly List<ISellerWarehouseEvent> _events = [];
    
    public SellerWarehouseId SellerWarehouseId => _sellerWarehouseData.SellerWarehouseId;

    public static SellerWarehouse Create(CreateSellerWarehouseRequest request)
    {
        var data = new SellerWarehouseData()
        {
            SellerWarehouseId = request.SellerWarehouseId,
            State = State.Created,
            ConnectedDropoffPointId = null
        };

        return new SellerWarehouse(data, changeDropoffPointProcess: null);
    }

    public static SellerWarehouse Restore(SellerWarehouseData sellerWarehouseData, ChangeDropoffPointProcessData? changeDropoffPointProcessData) => 
        new(sellerWarehouseData, changeDropoffPointProcessData);

    private SellerWarehouse(SellerWarehouseData sellerWarehouseData, ChangeDropoffPointProcessData? changeDropoffPointProcess)
    {
        _sellerWarehouseData = sellerWarehouseData;
        _changeDropoffPointProcess = changeDropoffPointProcess;
    }

    public void StartDropoffPointChange(SetDropoffPointRequest request, DropoffPoint dropoffPoint)
    {
        VerifySellerWarehouseId(request.SellerWarehouseId);
        if (_sellerWarehouseData.ConnectedDropoffPointId == request.DropoffPointId)
        {
            return;
        }
        
        if (_changeDropoffPointProcess != null)
        {
            throw new DomainException("Cannot change dropoff point since another change has been already started");
        }
        
        dropoffPoint.VerifyCanConnect(SellerWarehouseId);
        _changeDropoffPointProcess = new ChangeDropoffPointProcessData
        {
            SellerWarehouseId = SellerWarehouseId,
            OldDropoffPointId = _sellerWarehouseData.ConnectedDropoffPointId,
            NewDropoffPointId = request.DropoffPointId
        };
        
        _events.Add(new SellerWarehouseRequestedConnection(SellerWarehouseId, request.DropoffPointId));
    }

    public void OnDropoffPointConfirmedConnection(DropoffPointApprovedConnection request)
    {
        VerifySellerWarehouseId(request.SellerWarehouseId);
        if (_changeDropoffPointProcess == null)
        {
            throw new DomainException("Change dropoff point process has not been started");
        }
        
        _sellerWarehouseData =  _sellerWarehouseData with
        {
            ConnectedDropoffPointId = _changeDropoffPointProcess.NewDropoffPointId
        };
        
        if (_changeDropoffPointProcess.OldDropoffPointId is not null)
        {
            _events.Add(new SellerWarehouseRequestedDisconnection(
                SellerWarehouseId,
                _changeDropoffPointProcess.OldDropoffPointId.Value));
        }
        else
        {
            // completed
            _changeDropoffPointProcess = null;
        }
    }

    public void OnDropoffPointDeclinedConnection(DropoffPointDeclinedConnection request)
    {
        VerifySellerWarehouseId(request.SellerWarehouseId);
        // complete process, keep old value
        _changeDropoffPointProcess = null;
    }

    public void Open(OpenSellerWarehouseRequest request)
    {
        VerifySellerWarehouseId(request.SellerWarehouseId);
        if (_sellerWarehouseData.State == State.Open)
        {
            return;
        }

        if (_sellerWarehouseData.ConnectedDropoffPointId is null)
        {
            throw new DomainException($"Can not open seller warehouse {SellerWarehouseId} " +
                                      $"since connected dropoff point id is not set");
                
        }
        
        ChangeState(State.Open);
    }

    public void Close(CloseSellerWarehouseRequest request)
    {
        VerifySellerWarehouseId(request.SellerWarehouseId);
        if (_sellerWarehouseData.State == State.Closed)
        {
            return;
        }
        
        ChangeState(State.Closed);
        if (_sellerWarehouseData.ConnectedDropoffPointId.HasValue)
        {
            _events.Add(new SellerWarehouseRequestedDisconnection(SellerWarehouseId, _sellerWarehouseData.ConnectedDropoffPointId.Value));
            _sellerWarehouseData = _sellerWarehouseData with
            {
                ConnectedDropoffPointId = null
            };
        }
    }

    public SellerWarehouseData GetDataToSave() => _sellerWarehouseData;

    public ChangeDropoffPointProcessData? GetChangeDropoffPointProcessDataToSave() => _changeDropoffPointProcess;
    
    public IReadOnlyCollection<ISellerWarehouseEvent> TakeEvents()
    {
        var copy = _events.ToArray();
        _events.Clear();
        return copy;
    }

    private void VerifySellerWarehouseId(SellerWarehouseId sellerWarehouseId)
    {
        if (sellerWarehouseId != _sellerWarehouseData.SellerWarehouseId)
        {
            throw new DomainException($"Unknown seller warehouse id {sellerWarehouseId}");
        }
    }

    private void ChangeState(State newState)
    {
        if (_sellerWarehouseData.State == newState)
        {
            return;
        }
        
        if (VerifyStateTransition(_sellerWarehouseData.State, newState) == false)
        {
            throw new DomainException($"Invalid state transition: {_sellerWarehouseData.State} -> {newState}");
        }
        
        _sellerWarehouseData = _sellerWarehouseData with { State = newState };
    }

    private static bool VerifyStateTransition(State oldState, State newState)
    {
        if (AllowedStateTransitions.TryGetValue(oldState, out var allowedStates) == false)
        {
            return false;
        }
        
        return allowedStates.Contains(newState);
    }
}