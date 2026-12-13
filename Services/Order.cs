using System;
using System.Collections.Generic;
using System.Text;


using BrewAndBliss.Models;

namespace BrewAndBliss.Services
{
    public class Order
    {
        private readonly List<OrderItem> _items = new List<OrderItem>();

        public IReadOnlyList<OrderItem> Items
        {
            get { return _items.AsReadOnly(); }
        }

        public void AddProduct(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            OrderItem existingItem = _items.FirstOrDefault(
                item => item.Product.Name == product.Name
            );

            if (existingItem != null)
            {
                existingItem.IncreaseQuantity(quantity);
            }
            else
            {
                _items.Add(new OrderItem(product, quantity));
            }
        }

        public bool RemoveProduct(string productName, int quantity)
        {
            OrderItem item = _items.FirstOrDefault(
                x => string.Equals(
                    x.Product.Name,
                    productName.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (item == null)
                return false;

            if (quantity <= 0 || quantity > item.Quantity)
                throw new ArgumentException("Invalid removal quantity.");

            if (quantity == item.Quantity)
            {
                _items.Remove(item);
            }
            else
            {
                item.DecreaseQuantity(quantity);
            }

            return true;
        }


        public void Clear()
        {
            _items.Clear();
        }

        public decimal GetSubtotal()
        {
            return _items.Sum(item => item.TotalPrice);
        }
    }
}
