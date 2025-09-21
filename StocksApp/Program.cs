using ServiceContracts;
using Services;
using StocksApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.Configure<StockOptions>(builder.Configuration.GetSection("TradingOptions"));
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddScoped<IFinnhubService, FinnhubService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.Run();
