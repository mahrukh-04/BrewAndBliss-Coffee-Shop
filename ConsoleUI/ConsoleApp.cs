using System;
using System.Collections.Generic;
using System.Text;
using BrewAndBliss.Models;
using BrewAndBliss.Services;

namespace BrewAndBliss.ConsoleUI
{
    public class ConsoleApp
    {
        private readonly Order _order = new Order();
        private readonly BillingService _billing = new BillingService();

        private readonly List<Product> _products = new List<Product>
        {
            new Coffee("Cappuccino", 650m, "Rich espresso with steamed milk"),
            new Coffee("Latte", 700m, "Smooth and creamy coffee"),
            new Coffee("Americano", 500m, "Classic black coffee"),
            new Bakery("Chocolate Muffin", 350m, "Soft chocolate muffin"),
            new Bakery("Croissant", 400m, "Buttery and flaky pastry")
        };

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("       BREW & BLISS CAFE");
                Console.WriteLine("================================");
                Console.WriteLine("1. View Menu");
                Console.WriteLine("2. Add Product to Cart");
                Console.WriteLine("3. View Cart");
                Console.WriteLine("4. Remove Product");
                Console.WriteLine("5. Checkout");
                Console.WriteLine("6. Exit");

                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ShowMenu();
                        break;

                    case "2":
                        AddToCart();
                        break;

                    case "3":
                        ShowCart();
                        break;

                    case "4":
                        RemoveFromCart();
                        break;

                    case "5":
                        Checkout();
                        break;

                    case "6":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option!");
                        Pause();
                        break;
                }
            }
        }

        private void ShowMenu()
        {
            Console.Clear();

            Console.WriteLine("             OUR MENU");

            for (int i = 0; i < _products.Count; i++)
            {
                Product product = _products[i];

                Console.WriteLine(
                    $"{i + 1}. {product.Name} | {product.GetCategory()} | Rs. {product.Price}"
                );
            }

            Pause();
        }

        private void AddToCart()
        {
            ShowProducts();

            Console.Write("\nEnter product number: ");

            if (!int.TryParse(Console.ReadLine(), out int index) ||
                index < 1 || index > _products.Count)
            {
                Console.WriteLine("Invalid product number.");
                Pause();
                return;
            }

            Console.Write("Enter quantity: ");

            if (!int.TryParse(Console.ReadLine(), out int quantity) ||
                quantity <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                Pause();
                return;
            }

            _order.AddProduct(_products[index - 1], quantity);

            Console.WriteLine("Product added successfully!");

            Pause();
        }

        private void ShowProducts()
        {
            Console.WriteLine("\nAVAILABLE PRODUCTS");

            for (int i = 0; i < _products.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {_products[i].Name} - Rs. {_products[i].Price}"
                );
            }
        }

        private void ShowCart()
        {
            Console.Clear();

            Console.WriteLine("YOUR CART");

            if (_order.Items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
            }
            else
            {
                foreach (OrderItem item in _order.Items)
                {
                    Console.WriteLine(
                        $"{item.Product.Name} x {item.Quantity} = Rs. {item.TotalPrice}"
                    );
                }

                Console.WriteLine(
                    $"\nSubtotal: Rs. {_order.GetSubtotal()}"
                );
            }

            Pause();
        }


        private void RemoveFromCart()
        {
            Console.Clear();
            ShowCartWithoutPause();

            Console.Write("\nEnter product name to remove: ");
            string name = (Console.ReadLine() ?? "").Trim();

            OrderItem item = _order.Items.FirstOrDefault(
                x => string.Equals(
                    x.Product.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (item == null)
            {
                Console.WriteLine("\nInvalid product name! Product not found.");
                Pause();
                return;
            }

            Console.WriteLine($"Available quantity: {item.Quantity}");
            Console.Write("Enter quantity to remove: ");

            if (!int.TryParse(Console.ReadLine(), out int quantity)
                || quantity <= 0
                || quantity > item.Quantity)
            {
                Console.WriteLine("\nInvalid quantity!");
                Pause();
                return;
            }

            _order.RemoveProduct(item.Product.Name, quantity);

            Console.WriteLine("\nProduct quantity removed successfully!");
            Pause();
        }


        private void ShowCartWithoutPause()
        {
            Console.WriteLine("YOUR CART");

            foreach (OrderItem item in _order.Items)
            {
                Console.WriteLine(
                    $"{item.Product.Name} x {item.Quantity}"
                );
            }
        }

        private void Checkout()
        {
            Console.Clear();

            decimal subtotal = _order.GetSubtotal();

            if (_order.Items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                Pause();
                return;
            }

            decimal discount = _billing.CalculateDiscount(subtotal);

            decimal total = _billing.CalculateFinalTotal(subtotal);

            Console.WriteLine("========== RECEIPT ==========");

            foreach (OrderItem item in _order.Items)
            {
                Console.WriteLine(
                    $"{item.Product.Name} x {item.Quantity} = Rs. {item.TotalPrice}"
                );
            }

            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Subtotal: Rs. {subtotal}");
            Console.WriteLine($"Discount: Rs. {discount}");
            Console.WriteLine($"TOTAL: Rs. {total}");
            Console.WriteLine("=============================");

            _order.Clear();

            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
