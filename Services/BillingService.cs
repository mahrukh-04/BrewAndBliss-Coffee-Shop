using System;
using System.Collections.Generic;
using System.Text;


namespace BrewAndBliss.Services
{
    public class BillingService
    {
        private const decimal DiscountRate = 0.10m;
        private const decimal DiscountLimit = 2000m;

        public decimal CalculateDiscount(decimal subtotal)
        {
            if (subtotal >= DiscountLimit)
                return subtotal * DiscountRate;

            return 0;
        }

        public decimal CalculateFinalTotal(decimal subtotal)
        {
            decimal discount = CalculateDiscount(subtotal);

            return subtotal - discount;
        }
    }
}
