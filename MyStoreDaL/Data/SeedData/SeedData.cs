using MyStoreDaL.DataBase;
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
                AppContext.BaseDirectory,       // مكان تشغيل الـ API
                "..", "..", "..", "..",         // نصعد للـ Solution root
                 "MyStoreDaL",                   // اسم مشروع DAL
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
    }
}
