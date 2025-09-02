using ServicesContracts.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Extensions
{
    public static class SellOrderExtensions
    {
        public static SellOrder ToEntity(this SellOrderRequest request) 
        {
            return new SellOrder()
            {
                DateAndTimeOfOrder = request.DateAndTimeOfOrder,
                Price = request.Price,
                Quantity = request.Quantity,
                SellOrderID = Guid.NewGuid(),
                StockName = request.StockName,
                StockSymbol = request.StockSymbol,
            };
        }
        public static SellOrderResponse ToResponse(this SellOrder entity) 
        {
            return new SellOrderResponse()
            {
                DateAndTimeOfOrder = entity.DateAndTimeOfOrder,
                Price = entity.Price,
                Quantity = entity.Quantity,
                StockName = entity.StockName,
                StockSymbol = entity.StockSymbol,
                SellOrderID = entity.SellOrderID,
                TradeAmount = entity.Price * entity.Quantity,
            };
        }

    }
}
