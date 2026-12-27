using MediatR;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.UseCases.DropoffPoints.Create;
    
public record CreateDropoffPointRequest(DropoffPointId DropoffPointId): IRequest<CreateDropoffPointResponse>;