using MediatR;
using RichDomainModel.Model;

namespace RichDomainModel.UseCases.SellerWarehouses.Create;

public class CreateSellerWarehouseHandler(ISellerWarehouseRepository repository): 
    IRequestHandler<CreateSellerWarehouseRequest, CreateSellerWarehouseResponse>
{
    public async Task<CreateSellerWarehouseResponse> Handle(CreateSellerWarehouseRequest request, CancellationToken cancellationToken)
    {
        var sellerWarehouse = SellerWarehouse.Create(request);
        await repository.Add(sellerWarehouse);
        return new CreateSellerWarehouseResponse();
    }
}