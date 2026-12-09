using System.Security.Cryptography;
using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.Menu.Queries.GetPublicMenu;
using CafeHub.Application.Features.Orders;
using CafeHub.Application.Features.TableSessions;
using CafeHub.Infrastructure.Persistence;
using CafeHub.Infrastructure.Security;
using CafeHub.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CafeHub.Infrastructure;

/// <summary>Composition root for persistence, clock and domain event dispatch.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<CafeHubDbContext>((provider, options) =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Postgres")
                ?? throw new InvalidOperationException(
                    "Connection string 'Postgres' is not configured. Set ConnectionStrings:Postgres or the " +
                    "ConnectionStrings__Postgres environment variable.");

            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsAssembly(typeof(CafeHubDbContext).Assembly.GetName().Name));
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<CafeHubDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<ITableSessionStore, TableSessionStore>();
        services.AddScoped<ITableSessionReader, TableSessionReader>();
        services.AddScoped<IPublicMenuReader, PublicMenuReader>();
        services.AddScoped<IOrderStore, OrderStore>();
        services.AddScoped<IOrderReader, OrderReader>();
        services.AddSingleton<IClock, SystemClock>();

        services.AddSingleton<ITableSessionTokenGenerator>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var secret = configuration["Sessions:TokenSecret"];

            // Fallback keeps local development runnable without a secret. Tokens are then tied
            // to the process lifetime and are re-issued when the same table is scanned again.
            if (string.IsNullOrWhiteSpace(secret))
            {
                secret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            }

            return new TableSessionTokenGenerator(secret);
        });

        return services;
    }
}
