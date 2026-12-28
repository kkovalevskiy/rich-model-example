namespace RichDomainModel.DataAccess.EntityFramework.Model;

public class DomainEventRow
{
    public long OutboxMessageId { get; set; }

    public required string AggregateType { get; set; }

    public long AggregateId { get; set; }

    public required string EventType { get; set; }

    public required string Payload { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ProcessedAt { get; set; }
}
