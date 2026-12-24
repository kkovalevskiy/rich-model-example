using MediatR;

namespace DomainModel.UseCases.SetupDropoffPoint;

public class SetupDropoffPointRequestHandler : IRequestHandler<SetupDropoffPointRequest, SetupDropoffPointResponse>
{
    public Task<SetupDropoffPointResponse> Handle(SetupDropoffPointRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new SetupDropoffPointResponse());
    }
}