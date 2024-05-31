using System.Collections.Concurrent;
using StackExchange.Redis;

namespace HybirdFrameworkCore.Redis;

public class RedisHelper : IDisposable
{
    private readonly ConcurrentDictionary<string, ConnectionMultiplexer> _connections;

    //连接字符串
    private readonly string _connectionString;

    //默认数据库
    private readonly int _defaultDB;

    //实例名称
    private readonly string _instanceName;

    /// <summary>
    /// </summary>
    /// <param name="connectionString">连接字符串</param>
    /// <param name="instanceName">实例名称</param>
    /// <param name="defaultDB">默认数据库</param>
    public RedisHelper(string connectionString, string instanceName, int defaultDB = 0)
    {
        _connectionString = connectionString;
        _instanceName = instanceName;
        _defaultDB = defaultDB;
        _connections = new ConcurrentDictionary<string, ConnectionMultiplexer>();
    }

    public void Dispose()
    {
        if (_connections != null && _connections.Count > 0)
            foreach (var item in _connections.Values)
                item.Close();
    }

    /// <summary>
    ///     获取ConnectionMultiplexer
    /// </summary>
    /// <returns></returns>
    private ConnectionMultiplexer GetConnect()
    {
        return _connections.GetOrAdd(_instanceName, p => ConnectionMultiplexer.Connect(_connectionString));
    }

    /// <summary>
    ///     获取数据库
    /// </summary>
    /// <param name="configName"></param>
    /// <param name="db">默认为0：优先代码的db配置，其次config中的配置</param>
    /// <returns></returns>
    public IDatabase GetDatabase()
    {
        return GetConnect().GetDatabase(_defaultDB);
    }

    /// <summary>
    ///     获取数据库
    /// </summary>
    /// <param name="configName"></param>
    /// <param name="db">默认为0：优先代码的db配置，其次config中的配置</param>
    /// <returns></returns>
    public IDatabase GetDatabase(int defaultDB)
    {
        return GetConnect().GetDatabase(_defaultDB);
    }

    public IServer GetServer(string configName = null, int endPointsIndex = 0)
    {
        var confOption = ConfigurationOptions.Parse(_connectionString);
        return GetConnect().GetServer(confOption.EndPoints[endPointsIndex]);
    }

    public ISubscriber GetSubscriber(string configName = null)
    {
        return GetConnect().GetSubscriber();
    }

    /// <summary>
    ///     获取Redis中的值（同步版本）
    /// </summary>
    /// <param name="key">键</param>
    /// <returns>对应的值，如果键不存在则返回null</returns>
    public string? GetStrValue(string key)
    {
        var db = GetConnect().GetDatabase(_defaultDB);
        return db.StringGet(key);
    }

    /// <summary>
    /// 先进先出队列
    /// </summary>
    /// <param name="topic"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public void PublishAsync(string topic, string value)
    {
        ISubscriber sub = GetConnect().GetSubscriber();
        sub.PublishAsync(topic, value);
    }


    /// <summary>
    ///     获取Redis中的值（异步版本）
    /// </summary>
    /// <param name="key">键</param>
    /// <returns>一个表示异步操作的任务，任务的结果是对应的值，如果键不存在则返回null</returns>
    public async Task<string?> GetAsync(string key)
    {
        var db = GetConnect().GetDatabase(_defaultDB);
        return await db.StringGetAsync(key);
    }

    /// <summary>
    ///     设置Redis中的值（同步版本）
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="value">值</param>
    /// <param name="expiry">值</param>
    /// <returns>操作是否成功</returns>
    public bool SetKeyValueStr(string key, string value, TimeSpan? expiry = default(TimeSpan?))
    {
        var db = GetConnect().GetDatabase(_defaultDB);
        return db.StringSet(key, value, expiry);
    }

    /// <summary>
    ///     设置Redis中的值（异步版本）
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="value">值</param>
    /// <returns>一个表示异步操作的任务</returns>
    public async Task<bool> SetAsync(string key, string value)
    {
        var db = GetConnect().GetDatabase(_defaultDB);
        return await db.StringSetAsync(key, value);
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public List<string> GetStrListValue(string key)
    {
        var db = GetConnect().GetDatabase(_defaultDB);
        RedisValue[] redisValues = db.ListRange(key);
        // 将RedisValue数组转换为string的List  
        return redisValues.Select(value => (string)value).ToList();
    }
    /// <summary>
    /// 设置一个 Redis LIST  
    /// </summary>
    /// <param name="key"></param>
    /// <param name="values"></param>
    public void SetListInRedis(string key, List<string> values)
    {
        var db = GetConnect().GetDatabase(_defaultDB);
        // 清空已存在的key（如果需要的话）  
        db.KeyDelete(key); // 注意：这将会删除key及其关联的所有数据  
        // 将List<string>中的每个元素推送到Redis LIST的右边  
        values.ForEach(value => db.ListRightPush(key, value));
    }


    public bool Remove(string key)
    {
        var db = GetConnect().GetDatabase(_defaultDB);
        return db.KeyDelete(key);
    }

}