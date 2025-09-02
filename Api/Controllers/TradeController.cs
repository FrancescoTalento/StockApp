using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ServicesContracts.DTO;
using ServicesContracts.Interfaces;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Api.Controllers
{
    [Controller]
    [Route("[controller]")]
    public class TradeController:Controller
    {
        private readonly IFinnhubService _finnhubService;
        private readonly IStocksService _stocksService;

        private readonly IOptions<TradingOptions> _tradeOptions;
        private readonly IOptions<FinHubApiOptions> _finHubApiOptions;

        public TradeController(IFinnhubService finnhubService, IStocksService stocksService, IOptions<TradingOptions> tradeOptions, IOptions<FinHubApiOptions> finubOption)
        {
            this._finnhubService = finnhubService;
            this._stocksService = stocksService;

            this._tradeOptions = tradeOptions;
            this._finHubApiOptions = finubOption;
        }

        private Orders CreateOrdersModel()
        {
            return new Orders()
            {
                BuyOrders = this._stocksService.GetBuyOrders(),
                SellOrders = this._stocksService.GetSellOrders(),
            };
        }


        [HttpPost]
        [Route("Index")]
        public IActionResult IndexPost([FromForm] string stockSymbol)
        {
            return RedirectToAction(nameof(Index),new { stockSymbol } );
        }

        [HttpGet]
        [Route("/")]
        [Route("[action]")]
        public async Task<IActionResult> Index([FromQuery] string? stockSymbol)
        {
            if (stockSymbol == null) { return View("Index"); }
            
            try
            {
                var companyInfo = await this._finnhubService.GetCompanyProfile(stockSymbol);
                var stockInfo = await this._finnhubService.GetStockPriceQuote(stockSymbol);

                StockTrade stockTrade = new StockTrade()
                {
                    Price = Convert.ToDouble(stockInfo?["c"].ToString()),
                    Quantity = Convert.ToUInt32(this._tradeOptions?.Value?.DefaultOrderQuantityMyProperty ?? 100),
                    StockName = companyInfo?["name"].ToString() ?? "",
                    StockSymbol = stockSymbol,
                };

                ViewBag.FinnhubToken = this._finHubApiOptions.Value.Key;

                
                return View("Index", stockTrade);
            }
            catch (Exception ex)
            {
               
                ViewBag.Errors =  new List<string>() { ex.Message };
                ViewBag.StockSymbol = stockSymbol;
                return View("Index");
            }


        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult BuyOrder([FromForm] BuyOrderRequest buyOrderRequest, [FromForm] StockTrade stockTrade)
        {

            buyOrderRequest.DateAndTimeOfOrder = DateTime.Now;
            ModelState.Clear();

            TryValidateModel(buyOrderRequest);
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(e => e.Errors).SelectMany(e => e.ErrorMessage).ToList();
                return View("Index", stockTrade);
            }


            this._stocksService.CreateBuyOrder(buyOrderRequest);
            Orders orders = CreateOrdersModel();
            return View("Orders", orders);
        }

        

        [HttpPost]
        [Route("[action]")]
        public IActionResult SellOrder([FromForm] SellOrderRequest sellOrderRequest, [FromForm] StockTrade stockTrade)
        {
            sellOrderRequest.DateAndTimeOfOrder = DateTime.Now;

            ModelState.Clear();
            TryValidateModel(sellOrderRequest);

            if (!ModelState.IsValid) 
            {
                ViewBag.Errors = ModelState.Values.SelectMany(e => e.Errors).SelectMany(e => e.ErrorMessage).ToList();
                return View("Index", stockTrade);
            }
            this._stocksService.CreateSellOrder(sellOrderRequest);
            Orders orders = this.CreateOrdersModel();

            return View("Orders",orders);
        }

    }
}
