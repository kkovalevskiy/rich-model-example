using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RichDomainModel.DataAccess.EntityFramework.Model.Configurations;

public class DomainEventConfiguration : IEntityTypeConfiguration<DomainEventRow>
{
    public void Configure(EntityTypeBuilder<DomainEventRow> builder)
    {
        builder.ToTable("domain_events");

        builder.HasKey(e => e.OutboxMessageId)
            .HasName("pk_domain_events");

        builder.Property(e => e.OutboxMessageId)
            .HasColumnName("outbox_message_id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.AggregateType)
            .HasColumnName("aggregate_type")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(e => e.AggregateId)
            .HasColumnName("aggregate_id")
            .IsRequired();

        builder.Property(e => e.EventType)
            .HasColumnName("event_type")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(e => e.Payload)
            .HasColumnName("payload")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(e => e.ProcessedAt)
            .HasColumnName("processed_at");
    }
}
