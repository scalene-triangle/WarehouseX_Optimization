using System;
using System.Collections.Generic;
using System.Linq;

namespace WarehouseX.Application
{
    public class OrderProcessingOptimization
    {
        // Mock Entity Classes for Demonstration
        public class Order { public int Id { get; set; } public int ProductId { get; set; } public int Quantity { get; set; } }
        public class Product { public int Id { get; set; } public string Name { get; set; } }
        public class MockDatabaseContext { public List<Product> Products { get; set; } = new(); }

        /// <summary>
        /// OPTIMIZATION STRATEGY (Activity 3):
        /// - The original code contained an inefficient query pattern (N+1 query problem) 
        ///   where it repeatedly called the database inside a foreach loop.
        /// - The optimization below uses Copilot's suggestion to reduce redundant database calls
        ///   by fetching all required products into an in-memory dictionary beforehand.
        /// </summary>
        public void ProcessOrdersOptimized(List<Order> orders, MockDatabaseContext db)
        {
            // 1. Get a distinct list of required product IDs to avoid fetching unnecessary data
            var requiredProductIds = orders.Select(o => o.ProductId).Distinct().ToList();

            // 2. Efficient I/O: Execute a single database call instead of N calls.
            // Retrieve only the products we need and store them in a Dictionary for O(1) lookup.
            var productsDictionary = db.Products
                .Where(p => requiredProductIds.Contains(p.Id))
                .ToDictionary(p => p.Id);

            // 3. Fast Execution: Loop through the orders using local dictionary lookups.
            foreach (var order in orders)
            {
                if (productsDictionary.TryGetValue(order.ProductId, out var product))
                {
                    Console.WriteLine($"Order {order.Id}: {product.Name} - {order.Quantity}");
                }
                else
                {
                    Console.WriteLine($"Order {order.Id}: Product not found - Quantity: {order.Quantity}");
                }
            }
        }
    }
}
