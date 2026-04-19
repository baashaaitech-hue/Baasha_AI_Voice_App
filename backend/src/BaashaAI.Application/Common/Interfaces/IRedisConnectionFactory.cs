using StackExchange.Redis;

namespace BaashaAI.Application.Common.Interfaces;

public interface IRedisConnectionFactory
{
    IDatabase GetDatabase(int db = -1);
    ISubscriber GetSubscriber();
    IServer GetServer();
    Task<bool> PingAsync();
}
