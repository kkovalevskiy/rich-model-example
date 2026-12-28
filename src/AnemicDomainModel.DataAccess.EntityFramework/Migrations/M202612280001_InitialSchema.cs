using System.Data;
using FluentMigrator;

namespace AnemicDomainModel.DataAccess.EntityFramework.Migrations;

[Migration(202612280001)]
public class M202612280001_InitialSchema : Migration
{
    public override void Up()
    {
        Create.Table("dropoff_points")
            .WithColumn("dropoff_point_id")
                .AsInt64()
                .NotNullable()
                .PrimaryKey("pk_dropoff_points")
            .WithColumn("connected_seller_warehouses_count")
                .AsInt32()
                .NotNullable();

        Execute.Sql(
            "ALTER TABLE dropoff_points " +
            "ADD CONSTRAINT ck_dropoff_points_connected_seller_warehouses_count " +
            "CHECK (connected_seller_warehouses_count >= 0);");

        Create.Table("seller_warehouses")
            .WithColumn("seller_warehouse_id")
                .AsInt64()
                .NotNullable()
                .PrimaryKey("pk_seller_warehouses")
            .WithColumn("state")
                .AsInt16()
                .NotNullable()
            .WithColumn("connected_dropoff_point_id")
                .AsInt64()
                .Nullable();

        Execute.Sql(
            "ALTER TABLE seller_warehouses " +
            "ADD CONSTRAINT ck_seller_warehouses_state " +
            "CHECK (state IN (1, 2, 3));");

        Create.ForeignKey("fk_seller_warehouses_dropoff_points")
            .FromTable("seller_warehouses").ForeignColumn("connected_dropoff_point_id")
            .ToTable("dropoff_points").PrimaryColumn("dropoff_point_id")
            .OnDelete(Rule.None);

        Create.Index("ix_seller_warehouses_connected_dropoff_point_id")
            .OnTable("seller_warehouses")
            .OnColumn("connected_dropoff_point_id").Ascending();
    }

    public override void Down()
    {
        Delete.Table("seller_warehouses");
        Delete.Table("dropoff_points");
    }
}
