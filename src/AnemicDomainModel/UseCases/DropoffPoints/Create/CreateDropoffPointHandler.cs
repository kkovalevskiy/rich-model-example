using AnemicDomainModel.Model;
using MediatR;

namespace AnemicDomainModel.UseCases.DropoffPoints.Create;

public class CreateDropoffPointHandler(IDropoffPointRepository dropoffPointRepository): IRequestHandler<CreateDropoffPointRequest, CreateDropoffPointResponse>
{
    public async Task<CreateDropoffPointResponse> Handle(CreateDropoffPointRequest request, CancellationToken cancellationToken)
    {
        var dropoffPoint = new DropoffPoint
        {
            DropoffPointId = request.DropoffPointId,
            ConnectedSellerWarehousesCount = 0
        };
        await dropoffPointRepository.Add(dropoffPoint);
        return new CreateDropoffPointResponse();
    }
}