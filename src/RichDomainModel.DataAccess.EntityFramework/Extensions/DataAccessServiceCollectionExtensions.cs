using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RichDomainModel.DataAccess.EntityFramework.Repositories;
using RichDomainModel.Model;

namespace RichDomainModel.DataAccess.EntityFramework.Extensions;

public static class DataAccessServiceCollectionExtensions
{
    public static IServiceCollection AddRichDomainModelDataAccess(
        this IServiceCollection services,
        string connectionString) =>
        services
            .AddDbContext<RichDomainModelDbContext>(options => options.UseNpgsql(connectionString))
            .AddScoped<ISellerWarehouseRepository, SellerWarehouseRepository>()
            .AddScoped<IDropoffPointRepository, DropoffPointRepository>();
}
