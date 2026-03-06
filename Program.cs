using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace JsonParsing
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public bool InStock { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Read JSON file
                string jsonFilePath = "data.json";
                string jsonData = File.ReadAllText(jsonFilePath);

                // Parse JSON array into list of products
                List<Product> products = JsonConvert.DeserializeObject<List<Product>>(jsonData);

                // Display the parsed data
                Console.WriteLine("=== Product Inventory ===\n");

                foreach (var product in products)
                {
                    Console.WriteLine($"ID: {product.Id}");
                    Console.WriteLine($"Name: {product.Name}");
                    Console.WriteLine($"Category: {product.Category}");
                    Console.WriteLine($"Price: ${product.Price:F2}");
                    Console.WriteLine($"In Stock: {(product.InStock ? "Yes" : "No")}");
                    Console.WriteLine(new string('-', 40));
                }

                // Example: Filter products in stock
                Console.WriteLine("\n=== Products In Stock ===");
                var inStockProducts = products.Where(p => p.InStock).ToList();
                foreach (var product in inStockProducts)
                {
                    Console.WriteLine($"- {product.Name} (${product.Price:F2})");
                }

                // Example: Calculate total value of inventory
                decimal totalValue = products.Sum(p => p.Price);
                Console.WriteLine($"\nTotal Inventory Value: ${totalValue:F2}");

                // Example: Group by category
                Console.WriteLine("\n=== Products by Category ===");
                var groupedByCategory = products.GroupBy(p => p.Category);
                foreach (var group in groupedByCategory)
                {
                    Console.WriteLine($"\n{group.Key}:");
                    foreach (var product in group)
                    {
                        Console.WriteLine($"  - {product.Name} (${product.Price:F2})");
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Error: data.json file not found. Make sure it's in the same directory as the executable.");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error parsing JSON: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
    }
}
