using System.Text.Json;
using MediatR;
using RichDomainModel.DataAccess.EntityFramework.Model;
using RichDomainModel.Model;
using RichDomainModel.Model.Events;

namespace RichDomainModel.DataAccess.EntityFramework.Repositories;

internal static class DomainEventOutbox
{
    private static readonly JsonSerializerOptions SerializerOptions = new();

    public static void Add(RichDomainModelDbContext dbContext, IEnumerable<IRequest> domainEvents)
    {
        foreach (var domainEvent in domainEvents)
        {
            dbContext.DomainEvents.Add(CreateRow(domainEvent));
        }
    }

    private static DomainEventRow CreateRow(IRequest domainEvent)
    {
        var (aggregateType, aggregateId) = domainEvent switch
        {
            ISellerWarehouseEvent sellerWarehouseEvent =>
                ("seller_warehouse", sellerWarehouseEvent.SellerWarehouseId.Value),
            IDropoffPointEvent dropoffPointEvent =>
                ("dropoff_point", dropoffPointEvent.DropoffPointId.Value),
            _ => throw new DomainException($"Unknown domain event type {domainEvent.GetType().Name}")
        };

        return new DomainEventRow
        {
            AggregateType = aggregateType,
            AggregateId = aggregateId,
            EventType = EventTypeRegistry.GetName(domainEvent),
            Payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), SerializerOptions),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
