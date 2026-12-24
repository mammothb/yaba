using System.Reflection;
using FluentMigrator.Runner;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Yaba.Application;
using Yaba.Application.Ports.Outbound;
using Yaba.Infrastructure.Persistence;
using Yaba.Infrastructure.Persistence.Repositories;
using Yaba.Infrastructure.Settings;

namespace Yaba.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection collection,
        AppPaths paths
    )
    {
        Directory.CreateDirectory(paths.RootDirectory);
        string connectionString = new SqliteConnectionStringBuilder()
        {
            DataSource = Path.Combine(paths.RootDirectory, "portfolio.db"),
        }.ToString();

        // DB
        collection.AddSingleton<IDbConnectionFactory>(
            new SqliteConnectionFactory(connectionString)
        );
        collection
            .AddFluentMigratorCore()
            .ConfigureRunner(builder =>
                builder
                    .AddSQLite()
                    .WithGlobalConnectionString(connectionString)
                    .WithMigrationsIn(Assembly.GetExecutingAssembly())
            );
        collection.AddScoped<IPortfolioRepository, PortfolioRepository>();

        // Settings
        collection.AddSingleton<ISettingsStore, JsonSettingsStore>();

        return collection;
    }
}
