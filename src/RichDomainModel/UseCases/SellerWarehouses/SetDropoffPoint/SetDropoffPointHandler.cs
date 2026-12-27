using MediatR;
using RichDomainModel.Model;
using RichDomainModel.Model.Events;

namespace RichDomainModel.UseCases.SellerWarehouses.SetDropoffPoint;

public class SetDropoffPointHandler(
    ISellerWarehouseRepository sellerWarehouseRepository,
    IDropoffPointRepository dropoffPointRepository): 
    IRequestHandler<SetDropoffPointRequest, SetDropoffPointResponse>,
    IRequestHandler<SellerWarehouseRequestedConnection>,
    IRequestHandler<DropoffPointApprovedConnection>,
    IRequestHandler<DropoffPointDeclinedConnection>,
    IRequestHandler<SellerWarehouseRequestedDisconnection>
{
    public async Task<SetDropoffPointResponse> Handle(SetDropoffPointRequest request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await sellerWarehouseRepository.GetById(request.SellerWarehouseId);
        var dropoffPoint = await dropoffPointRepository.GetById(request.DropoffPointId);
        
        sellerWarehouse.StartDropoffPointChange(request, dropoffPoint);
        await sellerWarehouseRepository.Update(sellerWarehouse);
        return new SetDropoffPointResponse();
    }

    public async Task Handle(SellerWarehouseRequestedConnection request, CancellationToken cancellationToken)
    {
        var dropoffPoint = await dropoffPointRepository.GetById(request.DropoffPointCandidate);
        dropoffPoint.ConnectSellerWarehouse(request);
        await dropoffPointRepository.Update(dropoffPoint);
    }

    public async Task Handle(DropoffPointApprovedConnection request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await sellerWarehouseRepository.GetById(request.SellerWarehouseId);
        sellerWarehouse.OnDropoffPointConfirmedConnection(request);
        await sellerWarehouseRepository.Update(sellerWarehouse);
    }

    public async Task Handle(DropoffPointDeclinedConnection request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await sellerWarehouseRepository.GetById(request.SellerWarehouseId);
        sellerWarehouse.OnDropoffPointDeclinedConnection(request);
        await sellerWarehouseRepository.Update(sellerWarehouse);
    }

    public async Task Handle(SellerWarehouseRequestedDisconnection request, CancellationToken cancellationToken)
    {
        var dropoffPoint = await dropoffPointRepository.GetById(request.DropoffPointId);
        dropoffPoint.RemoveSellerWarehouse(request);
        await dropoffPointRepository.Update(dropoffPoint);
    }
}