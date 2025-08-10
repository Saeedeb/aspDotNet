
using Microsoft.Extensions.Caching.Memory;

namespace StateManagementAndConfiquration.AdapterPattern
{
    public class MemoryCacheProvider : ICacheAdapter
    {
        public IMemoryCache _cache { get; }
        public MemoryCacheProvider(IMemoryCache cache)
        {
            _cache = cache;
        }

     
        public T? Get<T>(string key)
        {
            return _cache.Get<T>(key);
        }

        public bool IsExist(string key)
        {
          return _cache.Get(key) != null;
        }

    

        public void Set<T>(string key, T value, TimeSpan expire)
        {
            _cache.Set(key, value,new MemoryCacheEntryOptions {
                AbsoluteExpiration = DateTime.Now.Add(expire) 
            });
        }
    }
}
