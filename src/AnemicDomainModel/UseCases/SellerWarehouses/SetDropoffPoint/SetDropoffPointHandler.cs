using AnemicDomainModel.Model;
using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.SetDropoffPoint;

public class SetDropoffPointHandler(
    ISellerWarehouseRepository sellerWarehouseRepository,
    IDropoffPointRepository dropoffPointRepository,
    ITransactionProvider transactionProvider): IRequestHandler<SetDropoffPointRequest, SetDropoffPointResponse>
{
    public const int MaxConnectedSellerWarehouses = 30;
    
    public async Task<SetDropoffPointResponse> Handle(SetDropoffPointRequest request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await sellerWarehouseRepository.GetById(request.SellerWarehouseId, cancellationToken);
        if (sellerWarehouse.ConnectedDropoffPointId == request.DropoffPointId)
        {
            // already connected
            return new SetDropoffPointResponse();
        }

        if (sellerWarehouse.State is State.Created or State.Open == false)
        {
            throw new DomainException(
                $"Can not set dropoff point for seller warehouse {request.SellerWarehouseId} since it's in {sellerWarehouse.State}");
        }
        
        var dropoffPoint = await dropoffPointRepository.GetById(request.DropoffPointId, cancellationToken);
        if (dropoffPoint.ConnectedSellerWarehousesCount == MaxConnectedSellerWarehouses)
        {
            throw new DomainException(
                $"Can not connect seller warehouse {request.SellerWarehouseId} to dropoff point {request.DropoffPointId} since limit has been reached");
        }
        
        var oldDropoffPoint = sellerWarehouse.ConnectedDropoffPointId.HasValue  ? 
            await dropoffPointRepository.GetById(sellerWarehouse.ConnectedDropoffPointId.Value, cancellationToken) 
            : null;

        sellerWarehouse.ConnectedDropoffPointId = dropoffPoint.DropoffPointId;
        dropoffPoint.ConnectedSellerWarehousesCount += 1;
        if (oldDropoffPoint != null)
        {
            oldDropoffPoint.ConnectedSellerWarehousesCount -= 1;
        }
        
        await using var transaction = await transactionProvider.BeginTransaction(cancellationToken);
        await sellerWarehouseRepository.Update(sellerWarehouse, cancellationToken);
        await dropoffPointRepository.Update(dropoffPoint, cancellationToken);
        if (oldDropoffPoint != null)
        {
            await dropoffPointRepository.Update(oldDropoffPoint, cancellationToken);
        }
        await transaction.Commit(cancellationToken);
        
        return new SetDropoffPointResponse();
    }
}