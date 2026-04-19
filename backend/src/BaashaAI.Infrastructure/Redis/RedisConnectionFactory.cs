using BaashaAI.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace BaashaAI.Infrastructure.Redis;

public sealed class RedisConnectionFactory : IRedisConnectionFactory, IDisposable
{
    private readonly Lazy<ConnectionMultiplexer> _connectionFactory;
    private readonly ILogger<RedisConnectionFactory> _logger;
    private bool _disposed;

    public RedisConnectionFactory(string connectionString, ILogger<RedisConnectionFactory> logger)
    {
        _logger = logger;
        _connectionFactory = new Lazy<ConnectionMultiplexer>(() =>
        {
            _logger.LogInformation("Establishing Redis connection...");
            var connection = ConnectionMultiplexer.Connect(connectionString);
            _logger.LogInformation("Redis connection established.");
            return connection;
        });
    }

    private ConnectionMultiplexer Connection => _connectionFactory.Value;

    public IDatabase GetDatabase(int db = -1) => Connection.GetDatabase(db);

    public ISubscriber GetSubscriber() => Connection.GetSubscriber();

    public IServer GetServer()
    {
        var endpoint = Connection.GetEndPoints().First();
        return Connection.GetServer(endpoint);
    }

    public async Task<bool> PingAsync()
    {
        try
        {
            var db = GetDatabase();
            var latency = await db.PingAsync();
            _logger.LogDebug("Redis ping: {LatencyMs}ms", latency.TotalMilliseconds);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis ping failed.");
            return false;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        if (_connectionFactory.IsValueCreated)
            _connectionFactory.Value.Dispose();
        _disposed = true;
    }
}
