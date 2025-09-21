using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Http;
using System.Net.Http;
using ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services
{
    public class FinnhubService : IFinnhubService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public FinnhubService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }
        public Dictionary<string, object>? GetCompanyProfile(string stockSymbol)
        {
            
            using (HttpClient httpclient = _httpClientFactory.CreateClient()) // Use GetHttpClient instead of CreateClient
            {
                HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/stock/profile2?symbol={stockSymbol}&token={_configuration["FinnhubToken"]}"),
                    Method = HttpMethod.Get
                };
                HttpResponseMessage httpResponseMessage = httpclient.Send(httpRequestMessage);
                Stream stream = httpResponseMessage.Content.ReadAsStream();
                StreamReader streamReader = new StreamReader(stream);
                string response = streamReader.ReadToEnd();

                Dictionary<string, object>? CompanyProfile = JsonSerializer.Deserialize<Dictionary<string, object>?>(response);
                if (CompanyProfile == null)
                {
                    throw new InvalidOperationException("No stock data found");
                }
                if (CompanyProfile.ContainsKey("error"))
                {
                    throw new InvalidOperationException($"Finnhub Error: {CompanyProfile["error"]}");
                }
                return CompanyProfile;
            }

        }
        public Dictionary<string, object>? GetStockPriceQuote(string stockSymbol)
        {
            using (HttpClient httpclient = _httpClientFactory.CreateClient()) // Use GetHttpClient instead of CreateClient
            {
                HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/quote?symbol={stockSymbol}&token={_configuration["FinnhubToken"]}"),
                    Method = HttpMethod.Get
                };
                HttpResponseMessage httpResponseMessage = httpclient.Send(httpRequestMessage);
                Stream stream = httpResponseMessage.Content.ReadAsStream();
                StreamReader streamReader = new StreamReader(stream);
                string response = streamReader.ReadToEnd();

                Dictionary<string, object>? StockPrice = JsonSerializer.Deserialize<Dictionary<string, object>?>(response);
                if (StockPrice == null)
                {
                    throw new InvalidOperationException("No stock data found");
                }
                if (StockPrice.ContainsKey("error"))
                {
                    throw new InvalidOperationException($"Finnhub Error: {StockPrice["error"]}");
                }
                return StockPrice;
            }

        }
    }
}
