using System;
using System.ComponentModel.DataAnnotations;


namespace Entities
{
    public  class SellOrder
    {
        [Key]
        public Guid SellOrderID { get; set; }
        [Required(ErrorMessage = "Stocks Symbol can't be null")]
        public string StockSymbol { get; set; }
        [Required(ErrorMessage = "Stocks Name can't be null")]
        public string StockName { get; set; }
        public DateTime DateAndTimeOfOrder { get; set; }
        [Range(1, 1000000, ErrorMessage = "Quantity should be between 1 and 1000000")]
        public uint Quantity { get; set; }
        [Range(1, 10000, ErrorMessage = "Price should be between 1 and 10000")]
        public double Price { get; set; }
    }
}
