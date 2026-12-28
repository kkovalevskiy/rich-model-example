using AnemicDomainModel.Model;
using AnemicDomainModel.DataAccess.EntityFramework.Repositories;
using AnemicDomainModel.DataAccess.EntityFramework.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnemicDomainModel.DataAccess.EntityFramework.Extensions;

public static class DataAccessServiceCollectionExtensions
{
    public static IServiceCollection AddAnemicDomainModelDataAccess(
        this IServiceCollection services,
        string connectionString) =>
        services
            .AddDbContext<AnemicDomainModelDbContext>(options => options.UseNpgsql(connectionString))
            .AddScoped<ISellerWarehouseRepository, SellerWarehouseRepository>()
            .AddScoped<IDropoffPointRepository, DropoffPointRepository>()
            .AddScoped<ITransactionProvider, EntityFrameworkTransactionProvider>();
}
