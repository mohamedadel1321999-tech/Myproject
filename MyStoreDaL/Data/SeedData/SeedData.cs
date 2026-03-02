using MyStoreDaL.DataBase;
using MyStoreDaL.Entites.Order;
using MyStoreDaL.Entites.Proudcts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyStoreDaL.Data.SeedData
{
    public class SeedData
    {
        public static async Task SeedProducts(AppDbContext context)
        {
            // لو الداتا بيز فاضية
            if (!context.Products.Any())
            {
                var path = Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "..",
                 "MyStoreDaL",
                   "Data",
                    "SeedData",
                    "products.json"
);

                var jsonData = await File.ReadAllTextAsync(path);
                var products = JsonSerializer.Deserialize<List<Product>>(jsonData);

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
        public static async Task SeedDeliveryMethods(AppDbContext context)
        {
            if (!context.DeliveryMethods.Any())
            {
                var path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
                                        "MyStoreDaL", "Data", "SeedData", "delivery.json");

                var jsonData = await File.ReadAllTextAsync(path);
                var methods = JsonSerializer.Deserialize<List<DeliveryMethod>>(jsonData);

                context.DeliveryMethods.AddRange(methods);
                await context.SaveChangesAsync();
            }
        }
    }
}