using StateManagementAndConfiquration.AdapterPattern;
using System.Runtime.CompilerServices;

namespace StateManagementAndConfiquration.extentions;

public static  class ServiceExtention
{
    public static IServiceCollection AddCache(this IServiceCollection services)
    {
        services.AddMemoryCache((options) => { });
        services.AddDistributedMemoryCache((options) => {  });
        //services.AddScoped<ICacheAdapter,DistributedCacheProvider>();
        services.AddScoped<ICacheAdapter, MemoryCacheProvider>();
        return services;
    }
}
