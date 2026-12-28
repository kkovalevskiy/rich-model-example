using Microsoft.EntityFrameworkCore;
using RichDomainModel.DataAccess.EntityFramework.Model;
using RichDomainModel.Model;

namespace RichDomainModel.DataAccess.EntityFramework;

public class RichDomainModelDbContext(DbContextOptions<RichDomainModelDbContext> options)
    : DbContext(options)
{
    public const string Schema = "rich";

    public DbSet<SellerWarehouseData> SellerWarehouses => Set<SellerWarehouseData>();

    public DbSet<DropoffPointData> DropoffPoints => Set<DropoffPointData>();

    public DbSet<DomainEventRow> DomainEvents => Set<DomainEventRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RichDomainModelDbContext).Assembly);
    }
}
