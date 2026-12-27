using AnemicDomainModel.Model;
using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.Open;

public class OpenSellerWarehouseHandler(ISellerWarehouseRepository repository): IRequestHandler<OpenSellerWarehouseRequest, OpenSellerWarehouseResponse>
{
    public async Task<OpenSellerWarehouseResponse> Handle(OpenSellerWarehouseRequest request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await repository.GetById(request.SellerWarehouseId);
        if (sellerWarehouse.State is State.Open)
        {
            // already opened
            return new OpenSellerWarehouseResponse();
        }
        
        if (sellerWarehouse.State is not State.Created)
        {
            throw new DomainException(
                $"Can open only created warehouses, but {request.SellerWarehouseId} was " +
                $"in {sellerWarehouse.State} state");
        }

        if (sellerWarehouse.ConnectedDropoffPointId is null)
        {
            throw new DomainException(
                $"Can not open warehouse without dropoff point, {request.SellerWarehouseId} " +
                $"seller warehouse has no connected dropoff point");
        }

        sellerWarehouse.State = State.Open;
        await repository.Update(sellerWarehouse);
        return new OpenSellerWarehouseResponse();
    }
}