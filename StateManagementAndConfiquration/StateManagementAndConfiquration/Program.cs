using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using StateManagementAndConfiquration;
using StateManagementAndConfiquration.AdapterPattern;
using StateManagementAndConfiquration.extentions;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
builder.Configuration.Sources.Clear();
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).
    //AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: false, reloadOnChange: true).
    AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true).
    //C:\Users\ebrahimi\AppData\Roaming\Microsoft\UserSecrets
    AddUserSecrets<Program>().
    AddEnvironmentVariables();
var config = builder.Configuration;
builder.Services.AddSession((option) =>
{
    option.IdleTimeout = TimeSpan.FromSeconds(10);
    option.IOTimeout = TimeSpan.FromSeconds(10);
    option.Cookie.IsEssential = true;


});
builder.Services.Configure<Customer>(config.GetSection("Customer"));

Customer opt = new Customer();
config.GetSection("Customer").Bind(opt);
builder.Services.AddSingleton(opt);

builder.Services.AddCache();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.UseSession();

app.MapGet("cache", async (HttpContext context, IMemoryCache cache, IDistributedCache dcache) =>
{
    int cont = cache.Get<int>(nameof(cont)) + 1;
    int cont2 = int.Parse(dcache.GetString(nameof(cont)) ?? "0") + 1;

    cache.Set<int>(nameof(cont), cont, new MemoryCacheEntryOptions
    {
        AbsoluteExpiration = DateTime.Now.AddSeconds(10),
    });

    dcache.SetString(nameof(cont), cont.ToString(), new DistributedCacheEntryOptions
    {
        AbsoluteExpiration = DateTime.Now.AddSeconds(10),

    });

    context.Response.ContentType = "html/text";
    context.Response.StatusCode = 200;
    await context.Response.WriteAsync($"  <h1> IMemoryCache {cont}</h1> <hr> <h1> IDistributedCache {cont2}</h1> ");

});
app.MapGet("adapter", async (HttpContext context, ICacheAdapter cache) =>
{
    int cont = cache.Get<int>(nameof(cont)) + 1;
  

    cache.Set(nameof(cont), cont, TimeSpan.FromSeconds(10));

    context.Response.ContentType= "text/html";
    context.Response.StatusCode = 200;
    await context.Response.WriteAsync($" <h1> ICacheAdapter {cont}</h1>  <hr>");
});
app.MapGet("injectByBind", async (HttpContext context, Customer customer) =>
{


    context.Response.ContentType = "text/html";
    context.Response.StatusCode = 200;
    await context.Response.WriteAsync($" <h1> customer Name : {customer.Name}</h1> <h1> customer Age : {customer.Age}</h1>  <hr>");
});
app.MapGet("iOptions", async (HttpContext context, IOptions<Customer> options) =>
{


    context.Response.ContentType = "text/html";
    context.Response.StatusCode = 200;
    await context.Response.WriteAsync($" <h1> customer Name : {options.Value?.Name}</h1> <h1> customer Age : {options.Value?.Age}</h1>  <hr>");
});
app.MapGet("config", async (IConfiguration config, HttpContext context) =>
{
    string logLevelDefault = config["Logging:LogLevel:Default"];

    context.Response.StatusCode = 200;
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync($"<h1>{logLevelDefault}</h1>");
});
app.MapGet("Secret", async (IConfiguration config, HttpContext context) =>
{
    string logLevelDefault = config["nameKey"];

    context.Response.StatusCode = 200;
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync($"<h1>{logLevelDefault}</h1>");
});
app.MapGet("sessionId", async ( HttpContext context) =>
{
    string session = context.Session.Id;

    context.Response.StatusCode = 200;
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync($"<h1>{session}</h1>");
});
app.MapGet("session", async (HttpContext context) =>
{
    int conter = int.Parse(context.Session.GetString("conter") ?? "0");
    conter++;
    string session = context.Session.Id;
    context.Session.Set("conter",Encoding.UTF8.GetBytes(conter.ToString()));
    context.Response.StatusCode = 200;
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync($"<h1>{session} : {conter}</h1>");
});

app.Run();
