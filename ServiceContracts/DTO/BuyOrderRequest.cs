using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Entities;

namespace ServiceContracts.DTO
{
    public class BuyOrderRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Stocks Symbol can't be null")]
        public string StockSymbol { get; set; }
        [Required(ErrorMessage = "Stocks Name can't be null")]
        public string StockName { get; set; }
        public DateTime DateAndTimeOfOrder { get; set; }
        [Range(1, 1000000, ErrorMessage = "Quantity should be between 1 and 1000000")]
        public uint Quantity { get; set; }
        [Range(1, 10000, ErrorMessage = "Price should be between 1 and 10000")]
        public double Price { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            List<ValidationResult> validationResults = new List<ValidationResult>();
            if (DateAndTimeOfOrder < Convert.ToDateTime("2000-01-01"))
            {
                validationResults.Add(new ValidationResult("Date of the order should not be older than Jan 01, 2000."));
            }
            return validationResults;
        }

        public BuyOrder ToBuyOrder() {             
            return new BuyOrder()
            {
                StockSymbol = this.StockSymbol,
                StockName = this.StockName,
                DateAndTimeOfOrder = this.DateAndTimeOfOrder,
                Quantity = this.Quantity,
                Price = this.Price
            };
        }
    }
}
