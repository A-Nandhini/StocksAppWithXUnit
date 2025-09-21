using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ServiceContracts;
using Services;
using StocksApp.Models;

namespace StocksApp.Controllers
{
    public class TradeController : Controller
    {
        private readonly IFinnhubService _finnhubService;
        private readonly IOptions<StockOptions> _options;
        private readonly IStockService _stocksService;
        private readonly IConfiguration _configuration;

        public TradeController(IOptions<StockOptions> options, IStockService stocksService, IFinnhubService finnhubService, IConfiguration configuration)
        {
            _options = options;
            _stocksService = stocksService;
            _finnhubService = finnhubService;
            _configuration = configuration;
        }
        [Route("Trade/Index")]
        [Route("/")]
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(_options.Value.DefaultStockSymbol))
                _options.Value.DefaultStockSymbol = "MSFT";


            Dictionary<string, object>? companyProfileDictionary = _finnhubService.GetCompanyProfile(_options.Value.DefaultStockSymbol);

            Dictionary<string, object>? stockQuoteDictionary = _finnhubService.GetStockPriceQuote(_options.Value.DefaultStockSymbol);


            //create model object
            StockTrade stockTrade = new StockTrade() { StockSymbol = _options.Value.DefaultStockSymbol };

            //load data from finnHubService into model object
            if (companyProfileDictionary != null && stockQuoteDictionary != null)
            {
                stockTrade = new StockTrade() { 
                    StockSymbol = Convert.ToString(companyProfileDictionary["ticker"]), 
                    StockName = Convert.ToString(companyProfileDictionary["name"]), 
                    Price = Convert.ToDouble(stockQuoteDictionary["c"].ToString()) 
                };
            }

            //Send Finnhub token to view
            ViewBag.FinnhubToken = _configuration["FinnhubToken"];

            return View(stockTrade);
        }
    }
}
