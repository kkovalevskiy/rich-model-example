using MediatR;
using RichDomainModel.Model;

namespace RichDomainModel.UseCases.SellerWarehouses.Open;

public class OpenSellerWarehouseHandler(ISellerWarehouseRepository repository): IRequestHandler<OpenSellerWarehouseRequest, OpenSellerWarehouseResponse>
{
    public async Task<OpenSellerWarehouseResponse> Handle(OpenSellerWarehouseRequest request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await repository.GetById(request.SellerWarehouseId);
        sellerWarehouse.Open(request);
        await repository.Update(sellerWarehouse);
        return new OpenSellerWarehouseResponse();
    }
}