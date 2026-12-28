using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;

namespace AnemicDomainModel.DataAccess.EntityFramework.Extensions;

public static class MigrationServiceCollectionExtensions
{
    public static IServiceCollection AddAnemicDomainModelMigrations(
        this IServiceCollection services,
        string connectionString)
    {
        services
            .AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
                .AddPostgres()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(MigrationServiceCollectionExtensions).Assembly).For.Migrations())
            .AddLogging(logging => logging.AddFluentMigratorConsole());

        return services;
    }

    public static void MigrateUp(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();
    }
}
