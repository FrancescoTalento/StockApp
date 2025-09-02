using Entities;
using ServicesContracts.DTO;
using ServicesContracts.Interfaces;
using Services.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Extensions;

namespace Services
{
    public class StockService : IStocksService
    {
        public List<BuyOrder> _buyOrder { get; set; }
        public List<SellOrder> _sellOrder { get; set; }

        public StockService() 
        {
            this._buyOrder = new List<BuyOrder>();
            this._sellOrder = new List<SellOrder>();
        }


        public BuyOrderResponse CreateBuyOrder(BuyOrderRequest? buyOrderRequest)
        {
            if(buyOrderRequest == null) { throw new ArgumentNullException(nameof(buyOrderRequest));}

            ValidatorHelper.Validate(buyOrderRequest);
            
            BuyOrder buyOrder = buyOrderRequest.ToEntity();
            this._buyOrder.Add(buyOrder);

            return buyOrder.ToResponse();
        }

        public SellOrderResponse CreateSellOrder(SellOrderRequest? sellOrderRequest)
        {
            if (sellOrderRequest == null) { throw new ArgumentException(nameof(sellOrderRequest)); }

            ValidatorHelper.Validate(sellOrderRequest);

            SellOrder sellOrder = sellOrderRequest.ToEntity();
            this._sellOrder.Add(sellOrder);
            return sellOrder.ToResponse();
        }

        public List<BuyOrderResponse> GetBuyOrders()
        {
            return this._buyOrder
                .Select(bc => bc.ToResponse())
                .ToList();
        }

        public List<SellOrderResponse> GetSellOrders()
        {
            return this._sellOrder
                .Select(bc => bc.ToResponse())
                .ToList();
        }
    }
}
