using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Infrastructure.Data;
using BaashaAI.Infrastructure.Data.Seed;
using BaashaAI.Infrastructure.Hubs;
using BaashaAI.Infrastructure.Redis;
using BaashaAI.Infrastructure.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BaashaAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
                    sqlOptions.CommandTimeout(30);
                });
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        var redisConnectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IRedisConnectionFactory>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<RedisConnectionFactory>>();
            return new RedisConnectionFactory(redisConnectionString, logger);
        });

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<IExcelParseService, ExcelParseService>();
        services.AddScoped<IExcelExportService, ExcelExportService>();
        services.AddSingleton<IParseProgressNotifier, SignalRParseProgressNotifier>();
        services.AddScoped<IKnowledgeStoreService, KnowledgeStoreService>();
        services.AddScoped<IDocumentTextExtractor, DocumentTextExtractor>();

        // Exotel + Call Queue
        services.AddHttpClient("Exotel");
        services.AddScoped<IExotelService, ExotelService>();
        services.AddScoped<ICallStatusNotifier, CallStatusNotifier>();
        services.AddSingleton<CallQueueService>();
        services.AddSingleton<ICallQueueService>(sp => sp.GetRequiredService<CallQueueService>());
        services.AddHostedService(sp => sp.GetRequiredService<CallQueueService>());

        return services;
    }
}
