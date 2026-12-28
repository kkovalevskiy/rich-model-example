using AnemicDomainModel.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnemicDomainModel.DataAccess.EntityFramework.Model.Configurations;

public class SellerWarehouseConfiguration : IEntityTypeConfiguration<SellerWarehouse>
{
    public void Configure(EntityTypeBuilder<SellerWarehouse> builder)
    {
        builder.ToTable("seller_warehouses");

        builder.HasKey(sw => sw.SellerWarehouseId)
            .HasName("pk_seller_warehouses");

        builder.Property(sw => sw.SellerWarehouseId)
            .HasColumnName("seller_warehouse_id")
            .ValueGeneratedNever();

        builder.Property(sw => sw.State)
            .HasColumnName("state")
            .HasColumnType("smallint")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(sw => sw.ConnectedDropoffPointId)
            .HasColumnName("connected_dropoff_point_id");

        builder.HasOne<DropoffPoint>()
            .WithMany()
            .HasForeignKey(sw => sw.ConnectedDropoffPointId)
            .HasConstraintName("fk_seller_warehouses_dropoff_points")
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
