using System;
using System.Collections.Generic;
using System.Text;


namespace BrewAndBliss.Models
{
    public abstract class Product : IOrderable
    {
        private string _name;
        private decimal _price;
        private string _description;

        public string Name
        {
            get { return _name; }
        }

        public decimal Price
        {
            get { return _price; }
        }

        public string Description
        {
            get { return _description; }
        }

        protected Product(string name, decimal price, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.");

            if (price <= 0)
                throw new ArgumentException("Price must be positive.");

            _name = name;
            _price = price;
            _description = description;
        }

        public decimal CalculatePrice(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            return Price * quantity;
        }

        public abstract string GetCategory();
    }
}
