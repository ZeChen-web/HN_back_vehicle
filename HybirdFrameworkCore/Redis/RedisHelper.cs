using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HybirdFrameworkCore.Redis;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace HybirdFrameworkCore.Redis

{
    public class RedisHelper : IDisposable
    {
        //连接字符串
        private string _connectionString;
        //实例名称
        private string _instanceName;
        //默认数据库
        private int _defaultDB;
 
        private ConcurrentDictionary<string, ConnectionMultiplexer> _connections;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="instanceName">实例名称</param>
        /// <param name="defaultDB">默认数据库</param>
        public RedisHelper(string connectionString, string instanceName,  int defaultDB = 0)
        {
            _connectionString = connectionString;
            _instanceName = instanceName;
            _defaultDB = defaultDB;
            _connections = new ConcurrentDictionary<string, ConnectionMultiplexer>();
        }
 
        /// <summary>
        /// 获取ConnectionMultiplexer
        /// </summary>
        /// <returns></returns>
        private ConnectionMultiplexer GetConnect()
        {
            return _connections.GetOrAdd(_instanceName, p => ConnectionMultiplexer.Connect(_connectionString));
        }
 
        /// <summary>
        /// 获取数据库
        /// </summary>
        /// <param name="configName"></param>
        /// <param name="db">默认为0：优先代码的db配置，其次config中的配置</param>
        /// <returns></returns>
        public IDatabase GetDatabase()
        {
            return GetConnect().GetDatabase(_defaultDB);
        }
        
        /// <summary>
        /// 获取数据库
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
        public void Dispose()
        {
            if (_connections != null && _connections.Count > 0)
            {
                foreach (var item in _connections.Values)
                {
                    item.Close();
                }
            }
        }

        /// <summary>  
        /// 获取Redis中的值（同步版本）  
        /// </summary>  
        /// <param name="key">键</param>  
        /// <returns>对应的值，如果键不存在则返回null</returns>  
        public string GetStrValue(string key)
        {
            var db = GetConnect().GetDatabase(_defaultDB);
            return db.StringGet(key);
        }

        /// <summary>  
        /// 获取Redis中的值（异步版本）  
        /// </summary>  
        /// <param name="key">键</param>  
        /// <returns>一个表示异步操作的任务，任务的结果是对应的值，如果键不存在则返回null</returns>  
        public async Task<string> GetAsync(string key)
        {
            var db = GetConnect().GetDatabase(_defaultDB);
            return await db.StringGetAsync(key);
        }

        /// <summary>  
        /// 设置Redis中的值（同步版本）  
        /// </summary>  
        /// <param name="key">键</param>  
        /// <param name="value">值</param>  
        /// <returns>操作是否成功</returns>  
        public bool SetKeyValueStr(string key, string value)
        {
            var db = GetConnect().GetDatabase(_defaultDB);
            return db.StringSet(key, value);
        }

        /// <summary>  
        /// 设置Redis中的值（异步版本）  
        /// </summary>  
        /// <param name="key">键</param>  
        /// <param name="value">值</param>  
        /// <returns>一个表示异步操作的任务</returns>  
        public async Task<bool> SetAsync(string key, string value)
        {
            var db = GetConnect().GetDatabase(_defaultDB);
            return await db.StringSetAsync(key, value);
        }
    }


}
