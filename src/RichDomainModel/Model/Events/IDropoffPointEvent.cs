using MediatR;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model.Events;

public interface IDropoffPointEvent : IRequest
{
    DropoffPointId DropoffPointId { get; }
}