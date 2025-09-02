using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ServicesContracts.Interfaces;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Controller]
    public class TradeController:Controller
    {
        private readonly IFinnhubService _finnhubService;
        private readonly IStocksService _stocksService;

        private readonly IOptions<TradingOptions> _tradeOptions;

        public TradeController(IFinnhubService finnhubService, IStocksService stocksService, IOptions<TradingOptions> options)
        {
            this._finnhubService = finnhubService;
            this._stocksService = stocksService;

            this._tradeOptions = options;
        }

        [HttpGet]   
        public async Task<IActionResult> Index()
        {
            string stockSymbol = this._tradeOptions.Value?.DefaultStockSymbol ?? "MSFT";
            try
            {
                var companyInfo = await this._finnhubService.GetCompanyProfile(stockSymbol);
                var stockInfo = await this._finnhubService.GetStockPriceQuote(stockSymbol);

                StockTrade stockTrade = new StockTrade()
                {
                    Price = Convert.ToDouble(stockInfo?["c"] ?? 0),
                    Quantity = Convert.ToUInt32(this._tradeOptions?.Value?.DefaultOrderQuantityMyProperty ?? 100),
                    StockName = companyInfo?["name"].ToString() ?? "",
                    StockSymbol = stockSymbol,
                };

                return View("Index", stockTrade);
            }
            catch (Exception ex)
            {
                ViewBag.ServerErro =  ex.Message;
                return View("Index");
            }


        }



    }
}
