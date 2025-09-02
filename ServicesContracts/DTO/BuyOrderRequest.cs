using ServicesContracts.DTO.CustomValidator;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesContracts.DTO
{
    public class BuyOrderRequest
    {
        [Required(ErrorMessage = "Stock Symbol can't be blank")]
        public string StockSymbol { get; set; }

        [Required(ErrorMessage = "Stock Name cant be blank")]
        public string StockName { get; set; }
        

        [MinDate("2000-01-01")]
        public DateTime DateAndTimeOfOrder { get; set; }


        
        [Range(1, 100_000, ErrorMessage = "Quantity should be between 1 and 100.000")]
        public uint Quantity { get; set; }

        
        [Range(1, 10_000, ErrorMessage = "Price should be between 1 and 10.000")]
        public double Price { get; set; }

    }
}
