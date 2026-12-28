using AnemicDomainModel.Model;
using Microsoft.EntityFrameworkCore;

namespace AnemicDomainModel.DataAccess.EntityFramework;

public class AnemicDomainModelDbContext(DbContextOptions<AnemicDomainModelDbContext> options)
    : DbContext(options)
{
    public DbSet<SellerWarehouse> SellerWarehouses => Set<SellerWarehouse>();

    public DbSet<DropoffPoint> DropoffPoints => Set<DropoffPoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AnemicDomainModelDbContext).Assembly);
}
