using System;
using System.Collections.Generic;
using System.Text;


namespace BrewAndBliss.Models
{
    public class OrderItem
    {
        public Product Product { get; private set; }

        public int Quantity { get; private set; }

        public decimal TotalPrice
        {
            get { return Product.CalculatePrice(Quantity); }
        }

        public OrderItem(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            Product = product;
            Quantity = quantity;
        }

        public void IncreaseQuantity(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");

            Quantity += amount;
        }
        public void DecreaseQuantity(int amount)
        {
            if (amount <= 0 || amount > Quantity)
                throw new ArgumentException("Invalid removal quantity.");

            Quantity -= amount;
        }

    }
}
