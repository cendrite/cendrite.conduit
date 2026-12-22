
using Conduit.Application.Contracts.RateLimiting;
using Conduit.Infrastructure.RateLimiting;
using Conduit.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using StackExchange.Redis;

namespace Conduit.Infrastructure.Extensions;

internal static class CachingExtensions
{
    internal static void AddValkey(this IServiceCollection services)
    {
        services.AddStackExchangeRedisCache(options =>
        {
            var serviceProvider = services.BuildServiceProvider();
            var valkeySettings = serviceProvider.GetRequiredService<IOptions<ValkeySettings>>().Value;

            options.ConfigurationOptions = valkeySettings.ToConfigurationOptions();
            options.InstanceName = "Cendrite.Conduit.API_";
        });

        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var valkeySettings = sp.GetRequiredService<IOptions<ValkeySettings>>().Value;
            return ConnectionMultiplexer.Connect(valkeySettings.ToConfigurationOptions());
        });

        services.AddHybridCache();

        services.AddCacheServices();
    }

    private static void AddCacheServices(this IServiceCollection services)
    {
        services.AddSingleton<IRateLimiter, RedisSlidingWindowRateLimiter>();
    }
}
