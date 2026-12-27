using MediatR;
using RichDomainModel.Model;

namespace RichDomainModel.UseCases.DropoffPoints.Create;

public class CreateDropoffPointHandler(IDropoffPointRepository dropoffPointRepository): IRequestHandler<CreateDropoffPointRequest, CreateDropoffPointResponse>
{
    public async Task<CreateDropoffPointResponse> Handle(CreateDropoffPointRequest request, CancellationToken cancellationToken)
    {
        var dropoffPoint = DropoffPoint.Create(request);
        await dropoffPointRepository.Add(dropoffPoint);
        return new CreateDropoffPointResponse();
    }
}