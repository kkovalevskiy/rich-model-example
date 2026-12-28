using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RichDomainModel.Model;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.DataAccess.EntityFramework.Model.Configurations;

public class SellerWarehouseConfiguration : IEntityTypeConfiguration<SellerWarehouseData>
{
    public void Configure(EntityTypeBuilder<SellerWarehouseData> builder)
    {
        builder.ToTable("seller_warehouses");

        builder.HasKey(sw => sw.SellerWarehouseId)
            .HasName("pk_seller_warehouses");

        builder.Property(sw => sw.SellerWarehouseId)
            .HasColumnName("seller_warehouse_id")
            .HasConversion(ValueObjectConverters.SellerWarehouseIdConverter)
            .ValueGeneratedNever();

        builder.Property(sw => sw.State)
            .HasColumnName("state")
            .HasColumnType("smallint")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(sw => sw.ConnectedDropoffPointId)
            .HasColumnName("connected_dropoff_point_id")
            .HasConversion(ValueObjectConverters.NullableDropoffPointIdConverter);

        builder.Property<DropoffPointId?>(SellerWarehouseShadowProperties.ChangeNewDropoffPointId)
            .HasColumnName("change_new_dropoff_point_id")
            .HasConversion(ValueObjectConverters.NullableDropoffPointIdConverter);

        builder.Property<DropoffPointId?>(SellerWarehouseShadowProperties.ChangeOldDropoffPointId)
            .HasColumnName("change_old_dropoff_point_id")
            .HasConversion(ValueObjectConverters.NullableDropoffPointIdConverter);

        builder.HasOne<DropoffPointData>()
            .WithMany()
            .HasForeignKey(sw => sw.ConnectedDropoffPointId)
            .HasConstraintName("fk_seller_warehouses_dropoff_points")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DropoffPointData>()
            .WithMany()
            .HasForeignKey(SellerWarehouseShadowProperties.ChangeNewDropoffPointId)
            .HasConstraintName("fk_seller_warehouses_change_new_dropoff_points")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DropoffPointData>()
            .WithMany()
            .HasForeignKey(SellerWarehouseShadowProperties.ChangeOldDropoffPointId)
            .HasConstraintName("fk_seller_warehouses_change_old_dropoff_points")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(sw => sw.ConnectedDropoffPointId)
            .HasDatabaseName("ix_seller_warehouses_connected_dropoff_point_id");

        // Npgsql maps this shadow property to the PostgreSQL system column "xmin",
        // which changes on every row update and therefore acts as a concurrency token.
        builder.Property<uint>("xmin")
            .IsConcurrencyToken()
            .ValueGeneratedOnAddOrUpdate();
    }
}
