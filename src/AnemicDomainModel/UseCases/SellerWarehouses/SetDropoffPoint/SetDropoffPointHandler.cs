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
        var sellerWarehouse = await sellerWarehouseRepository.GetById(request.SellerWarehouseId);
        if (sellerWarehouse.ConnectedDropoffPointId == request.DropoffPointId)
        {
            // already connected
            return new SetDropoffPointResponse();
        }

        if (sellerWarehouse.State is State.Closed)
        {
            throw new DomainException(
                $"Can not set dropoff point for seller warehouse {request.SellerWarehouseId} " +
                $"since it's in {sellerWarehouse.State}");
        }
        
        var dropoffPoint = await dropoffPointRepository.GetById(request.DropoffPointId);
        if (dropoffPoint.ConnectedSellerWarehousesCount == MaxConnectedSellerWarehouses)
        {
            throw new DomainException(
                $"Can not connect seller warehouse {request.SellerWarehouseId} to dropoff point " +
                $"{request.DropoffPointId} since limit has been reached");
        }
        
        var oldDropoffPoint = sellerWarehouse.ConnectedDropoffPointId.HasValue  
            ? await dropoffPointRepository.GetById(sellerWarehouse.ConnectedDropoffPointId.Value) 
            : null;

        // business logic
        sellerWarehouse.ConnectedDropoffPointId = dropoffPoint.DropoffPointId;
        dropoffPoint.ConnectedSellerWarehousesCount += 1;
        if (oldDropoffPoint != null)
        {
            oldDropoffPoint.ConnectedSellerWarehousesCount -= 1;
        }
        
        // transaction
        await using var transaction = await transactionProvider.BeginTransaction();
        await sellerWarehouseRepository.Update(sellerWarehouse);
        await dropoffPointRepository.Update(dropoffPoint);
        if (oldDropoffPoint != null)
        {
            await dropoffPointRepository.Update(oldDropoffPoint);
        }
        await transaction.Commit();
        
        return new SetDropoffPointResponse();
    }
}