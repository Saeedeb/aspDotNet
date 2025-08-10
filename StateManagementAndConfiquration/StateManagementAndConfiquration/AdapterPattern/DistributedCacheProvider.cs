
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace StateManagementAndConfiquration.AdapterPattern
{
    public class DistributedCacheProvider : ICacheAdapter
    {
        public IDistributedCache _cache { get; }
        public DistributedCacheProvider(IDistributedCache cache)
        {
            _cache = cache;
        }

     

   

        public T? Get<T>(string key) 
        {
            string? result= _cache.GetString(key);
            if (result == null)  return default;

            return JsonSerializer.Deserialize<T>(result);
        }

        public bool IsExist(string key)
        {
            return _cache.GetString(key) != null;
        }

    

        public void Set<T>(string key, T value)
        {
             _cache.SetString(key, JsonSerializer.Serialize(value));
        }

        public void Set<T>(string key, T value, TimeSpan expire)
        {
            _cache.SetString(key, JsonSerializer.Serialize(value), new DistributedCacheEntryOptions
            {
                AbsoluteExpiration = DateTime.Now.Add(expire)
            });
        }

    }
}
