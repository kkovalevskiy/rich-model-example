using MediatR;
using RichDomainModel.Model;

namespace RichDomainModel.UseCases.SellerWarehouses.Close;

public class CloseSellerWarehouseHandler(
    ISellerWarehouseRepository sellerWarehouseRepository): IRequestHandler<CloseSellerWarehouseRequest, CloseSellerWarehouseResponse>
{
    public async Task<CloseSellerWarehouseResponse> Handle(CloseSellerWarehouseRequest request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = await sellerWarehouseRepository.GetById(request.SellerWarehouseId);
        sellerWarehouse.Close(request);
        await sellerWarehouseRepository.Update(sellerWarehouse);
        return new CloseSellerWarehouseResponse();
    }
}