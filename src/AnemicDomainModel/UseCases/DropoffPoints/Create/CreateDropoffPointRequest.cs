using MediatR;

namespace AnemicDomainModel.UseCases.DropoffPoints.Create;
    
public record CreateDropoffPointRequest(long DropoffPointId): IRequest<CreateDropoffPointResponse>;