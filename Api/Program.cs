using Api.Models;
using Services;
using ServicesContracts.Interfaces;

namespace Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpClient();

            builder.Services.Configure<TradingOptions>(
                builder.Configuration.GetSection("TradingOptions")
                );
            builder.Services.Configure<FinHubApiOptions>(
               builder.Configuration.GetSection("FinHubApiOptions")
               );


            builder.Services.AddScoped<IFinnhubService, FinnhubService>();
            builder.Services.AddSingleton<IStocksService, StockService>();

            var app = builder.Build();
            app.UseStaticFiles();
            app.UseRouting();
            app.MapControllers();
            

            app.Run();
        }
    }
}
