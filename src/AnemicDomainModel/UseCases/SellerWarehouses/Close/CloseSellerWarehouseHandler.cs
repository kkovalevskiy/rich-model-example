using AnemicDomainModel.Model;
using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.Close;

public class CloseSellerWarehouseHandler(
    ISellerWarehouseRepository sellerWarehouseRepository,
    IDropoffPointRepository dropoffPointRepository,
    ITransactionProvider transactionProvider): IRequestHandler<CloseSellerWarehouseRequest, CloseSellerWarehouseResponse>
{
    public async Task<CloseSellerWarehouseResponse> Handle(CloseSellerWarehouseRequest request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await sellerWarehouseRepository.GetById(request.SellerWarehouseId);
        if (sellerWarehouse.State is State.Closed)
        {
            return new CloseSellerWarehouseResponse();
        }
        
        var dropoffPoint = sellerWarehouse.ConnectedDropoffPointId is not null
            ? await dropoffPointRepository.GetById(sellerWarehouse.ConnectedDropoffPointId.Value)
            : null;
        
        // business logic
        sellerWarehouse.State = State.Closed;
        sellerWarehouse.ConnectedDropoffPointId = null;
        dropoffPoint?.ConnectedSellerWarehousesCount -= 1;

        // transaction
        await using var transaction = await transactionProvider.BeginTransaction();
        
        await sellerWarehouseRepository.Update(sellerWarehouse);
        if (dropoffPoint is not null)
        {
            await dropoffPointRepository.Update(dropoffPoint);
        }
        await transaction.Commit();
        
        return new CloseSellerWarehouseResponse();
    }
}