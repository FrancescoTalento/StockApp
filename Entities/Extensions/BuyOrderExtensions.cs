using ServicesContracts.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Extensions
{
    public static class BuyOrderExtensions
    {

        public static BuyOrder ToEntity(this BuyOrderRequest request)
        {
            return new BuyOrder()
            {
                BuyOrderID = Guid.NewGuid(),
                DateAndTimeOfOrder = request.DateAndTimeOfOrder,
                Price = request.Price,
                Quantity = request.Quantity,
                StockName = request.StockName,
                StockSymbol = request.StockSymbol,
            };
        }

        public static BuyOrderResponse ToResponse(this BuyOrder entity) 
        {
            return new BuyOrderResponse()
            {
                BuyOrderID = entity.BuyOrderID,
                DateAndTimeOfOrder = entity.DateAndTimeOfOrder,
                Price = entity.Price,
                Quantity = entity.Quantity,
                StockName = entity.StockName,
                StockSymbol = entity.StockSymbol,
                TradeAmount = entity.Quantity * entity.Price
            };
        }


    }
}
