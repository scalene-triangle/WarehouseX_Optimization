using System;
using System.Collections.Generic;

namespace WarehouseX.Application
{
    public class OrderProcessingDebugging
    {
        // Mock Entity Classes for Demonstration
        public class Order { public int Id { get; set; } public int ProductId { get; set; } public int Quantity { get; set; } }
        public class Product { public int Id { get; set; } public int Stock { get; set; } }
        public class MockDatabaseContext { public List<Product> Products { get; set; } = new(); }

        private MockDatabaseContext db = new MockDatabaseContext();

        /// <summary>
        /// DEBUGGING STRATEGY (Activity 4):
        /// - The original code was prone to Null Reference Exceptions and didn't validate stock availability.
        /// - This improved version implements Copilot's debugging suggestions: 
        ///   1. Check for null values on crucial retrieved entities.
        ///   2. Validate edge cases to ensure logic holds (sufficient stock).
        ///   3. Comprehensive exception handling.
        /// </summary>
        public void ProcessOrder(Order order)
        {
            try
            {
                // Edge Case Validation: Ensure the order object itself isn't null before processing
                if (order == null)
                    throw new ArgumentNullException(nameof(order), "Order cannot be null.");

                var product = db.Products.Find(p => p.Id == order.ProductId);

                // Implemented null check to prevent Null Reference Exception
                if (product == null)
                {
                    throw new Exception("Product not found.");
                }

                // Implemented stock validation to prevent negative inventory edge case
                if (product.Stock < order.Quantity)
                {
                    throw new Exception("Insufficient stock.");
                }

                // Process the deduction safely
                product.Stock -= order.Quantity;
                Console.WriteLine($"Order {order.Id} processed successfully.");
            }
            catch (Exception ex)
            {
                // Error handling improvement: Gracefully catch the exception rather than crashing the application
                Console.WriteLine($"Error processing order {order?.Id}: {ex.Message}");
                // In a production environment, we would also log the exception to a centralized logging system here
            }
        }
    }
}
