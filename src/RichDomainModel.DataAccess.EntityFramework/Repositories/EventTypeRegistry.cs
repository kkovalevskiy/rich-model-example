using MediatR;
using RichDomainModel.Model.Events;
using RichDomainModel.Model;

namespace RichDomainModel.DataAccess.EntityFramework.Repositories;

internal static class EventTypeRegistry
{
    private static readonly Dictionary<string, Type> EventTypes = new[]
    {
        typeof(SellerWarehouseRequestedConnection),
        typeof(SellerWarehouseRequestedDisconnection),
        typeof(DropoffPointApprovedConnection),
        typeof(DropoffPointDeclinedConnection)
    }.ToDictionary(type => type.Name);

    public static string GetName(IRequest domainEvent)
    {
        var eventTypeName = domainEvent.GetType().Name;

        return EventTypes.ContainsKey(eventTypeName)
            ? eventTypeName
            : throw new DomainException($"Unknown domain event type {eventTypeName}");
    }

    public static Type GetClrType(string eventTypeName) =>
        EventTypes.TryGetValue(eventTypeName, out var clrType)
            ? clrType
            : throw new DomainException($"Unknown domain event type {eventTypeName}");
}
