using System.Data;
using FluentMigrator;
using RichDomainModel.DataAccess.EntityFramework;

namespace RichDomainModel.DataAccess.EntityFramework.Migrations;

[Migration(202612280002)]
public class M202612280002_RichInitialSchema : Migration
{
    private const string SchemaName = RichDomainModelDbContext.Schema;

    public override void Up()
    {
        Create.Schema(SchemaName);

        Create.Table("dropoff_points")
            .InSchema(SchemaName)
            .WithColumn("dropoff_point_id")
                .AsInt64()
                .NotNullable()
                .PrimaryKey("pk_dropoff_points")
            .WithColumn("connected_seller_warehouses_count")
                .AsInt32()
                .NotNullable();

        Execute.Sql(
            $"ALTER TABLE {SchemaName}.dropoff_points " +
            "ADD CONSTRAINT ck_dropoff_points_connected_seller_warehouses_count " +
            "CHECK (connected_seller_warehouses_count >= 0);");

        Create.Table("seller_warehouses")
            .InSchema(SchemaName)
            .WithColumn("seller_warehouse_id")
                .AsInt64()
                .NotNullable()
                .PrimaryKey("pk_seller_warehouses")
            .WithColumn("state")
                .AsInt16()
                .NotNullable()
            .WithColumn("connected_dropoff_point_id")
                .AsInt64()
                .Nullable()
            .WithColumn("change_new_dropoff_point_id")
                .AsInt64()
                .Nullable()
            .WithColumn("change_old_dropoff_point_id")
                .AsInt64()
                .Nullable();

        Execute.Sql(
            $"ALTER TABLE {SchemaName}.seller_warehouses " +
            "ADD CONSTRAINT ck_seller_warehouses_state " +
            "CHECK (state IN (1, 2, 3));");

        Execute.Sql(
            $"ALTER TABLE {SchemaName}.seller_warehouses " +
            "ADD CONSTRAINT ck_seller_warehouses_change_dropoff_point_process " +
            "CHECK (" +
                "(change_new_dropoff_point_id IS NULL AND change_old_dropoff_point_id IS NULL) " +
                "OR change_new_dropoff_point_id IS NOT NULL);");

        Create.ForeignKey("fk_seller_warehouses_dropoff_points")
            .FromTable("seller_warehouses").InSchema(SchemaName).ForeignColumn("connected_dropoff_point_id")
            .ToTable("dropoff_points").InSchema(SchemaName).PrimaryColumn("dropoff_point_id")
            .OnDelete(Rule.None);

        Create.ForeignKey("fk_seller_warehouses_change_new_dropoff_points")
            .FromTable("seller_warehouses").InSchema(SchemaName).ForeignColumn("change_new_dropoff_point_id")
            .ToTable("dropoff_points").InSchema(SchemaName).PrimaryColumn("dropoff_point_id")
            .OnDelete(Rule.None);

        Create.ForeignKey("fk_seller_warehouses_change_old_dropoff_points")
            .FromTable("seller_warehouses").InSchema(SchemaName).ForeignColumn("change_old_dropoff_point_id")
            .ToTable("dropoff_points").InSchema(SchemaName).PrimaryColumn("dropoff_point_id")
            .OnDelete(Rule.None);

        Create.Index("ix_seller_warehouses_connected_dropoff_point_id")
            .OnTable("seller_warehouses")
            .InSchema(SchemaName)
            .OnColumn("connected_dropoff_point_id").Ascending();

        Create.Table("domain_events")
            .InSchema(SchemaName)
            .WithColumn("outbox_message_id")
                .AsInt64()
                .NotNullable()
                .PrimaryKey("pk_domain_events")
                .Identity()
            .WithColumn("aggregate_type")
                .AsString(32)
                .NotNullable()
            .WithColumn("aggregate_id")
                .AsInt64()
                .NotNullable()
            .WithColumn("event_type")
                .AsString(128)
                .NotNullable()
            .WithColumn("payload")
                .AsCustom("jsonb")
                .NotNullable()
            .WithColumn("created_at")
                .AsDateTimeOffset()
                .NotNullable()
            .WithColumn("processed_at")
                .AsDateTimeOffset()
                .Nullable();

        Execute.Sql(
            $"ALTER TABLE {SchemaName}.domain_events " +
            "ADD CONSTRAINT ck_domain_events_aggregate_type " +
            "CHECK (aggregate_type IN ('seller_warehouse', 'dropoff_point'));");

        Execute.Sql(
            $"CREATE INDEX ix_domain_events_pending ON {SchemaName}.domain_events (outbox_message_id) " +
            "WHERE processed_at IS NULL;");
    }

    public override void Down()
    {
        Delete.Table("domain_events").InSchema(SchemaName);
        Delete.Table("seller_warehouses").InSchema(SchemaName);
        Delete.Table("dropoff_points").InSchema(SchemaName);
        Delete.Schema(SchemaName);
    }
}
