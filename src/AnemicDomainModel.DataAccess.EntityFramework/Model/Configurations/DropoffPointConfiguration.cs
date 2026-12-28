using AnemicDomainModel.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnemicDomainModel.DataAccess.EntityFramework.Model.Configurations;

public class DropoffPointConfiguration : IEntityTypeConfiguration<DropoffPoint>
{
    public void Configure(EntityTypeBuilder<DropoffPoint> builder)
    {
        builder.ToTable("dropoff_points");

        builder.HasKey(dp => dp.DropoffPointId)
            .HasName("pk_dropoff_points");

        builder.Property(dp => dp.DropoffPointId)
            .HasColumnName("dropoff_point_id")
            .ValueGeneratedNever();

        builder.Property(dp => dp.ConnectedSellerWarehousesCount)
            .HasColumnName("connected_seller_warehouses_count")
            .HasColumnType("integer")
            .IsRequired();

        // Npgsql maps this shadow property to the PostgreSQL system column "xmin",
        // which changes on every row update and therefore acts as a concurrency token.
        builder.Property<uint>("xmin")
            .IsConcurrencyToken()
            .ValueGeneratedOnAddOrUpdate();
    }
}
