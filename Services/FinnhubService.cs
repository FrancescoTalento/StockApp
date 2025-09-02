using Api.Models;
using Microsoft.Extensions.Options;
using ServicesContracts.Interfaces;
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
        private readonly IHttpClientFactory _factory;
        private readonly string _token;

        public FinnhubService(IHttpClientFactory factory, IOptions<FinHubApiOptions> options)
        {
            this._factory = factory;
            this._token = options.Value.Key;
        }
        public async Task<Dictionary<string, object>?> GetCompanyProfile(string stockSymbol)
        {
             HttpClient client = this._factory.CreateClient();
        //GetCompanyProfile: https://finnhub.io/api/v1/stock/profile2?symbol={symbol}&token={token}
            using HttpRequestMessage httpRequestMessage = new HttpRequestMessage() 
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://finnhub.io/api/v1/stock/profile2?symbol={stockSymbol}&token={_token}")
            };
            
            using var response = await client.SendAsync(httpRequestMessage);
            
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var content = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

            if (content is null) { throw new Exception("Nothing Found from server of the companyInfo"); };

            return content;

        }

        public async Task<Dictionary<string, object>?> GetStockPriceQuote(string stockSymbol)
        {
            HttpClient client = this._factory.CreateClient();

            using HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"GetStockPriceQuote: https://finnhub.io/api/v1/quote?symbol={stockSymbol}&token={_token}")
            };

            using HttpResponseMessage response = await client.SendAsync(httpRequestMessage);

            var json = await response.Content.ReadAsStringAsync();

            var content = JsonSerializer.Deserialize<Dictionary<string,object>>(json);

            if (content == null) throw new Exception("Nothing Found from server of the stockInfo");

            return content;
            //GetStockPriceQuote: https://finnhub.io/api/v1/quote?symbol={symbol}&token={token}
        }
    }
}
