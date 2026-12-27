using AnemicDomainModel.Model;
using MediatR;

namespace AnemicDomainModel.UseCases.SellerWarehouses.Create;

public class CreateSellerWarehouseHandler(ISellerWarehouseRepository repository): 
    IRequestHandler<CreateSellerWarehouseRequest, CreateSellerWarehouseResponse>
{
    public async Task<CreateSellerWarehouseResponse> Handle(CreateSellerWarehouseRequest request, CancellationToken cancellationToken)
    {
        // business logic
        var sellerWarehouse = new SellerWarehouse()
        {
            SellerWarehouseId =  request.SellerWarehouseId,
            State = State.Created
        };
        // transaction
        await repository.Add(sellerWarehouse);
        return new CreateSellerWarehouseResponse();
    }
}