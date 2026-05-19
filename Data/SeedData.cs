using Sami_Harun_examnensarbet_net24.Models;

namespace Sami_Harun_examnensarbet_net24.Data
{
        
        public static class SeedData
        {
            public static void Initialize(AppDbContext context)
            {
                if (context.Products.Any()) return;

                var products = new List<Product>
            {
                new Product { Name = "Laptop",      Price = 9999.00m, Stock = 50 },
                new Product { Name = "Mus",         Price = 299.00m,  Stock = 200 },
                new Product { Name = "Tangentbord", Price = 599.00m,  Stock = 150 },
                new Product { Name = "Skärm",       Price = 3499.00m, Stock = 75 },
                new Product { Name = "Headset",     Price = 899.00m,  Stock = 100 },
                new Product { Name = "Webbkamera",  Price = 499.00m,  Stock = 80 },
                new Product { Name = "USB-hubb",    Price = 199.00m,  Stock = 300 },
                new Product { Name = "Hårddisk",    Price = 799.00m,  Stock = 60 },
                new Product { Name = "Minneskort",  Price = 149.00m,  Stock = 400 },
                new Product { Name = "Skrivare",    Price = 1299.00m, Stock = 30 }
            };

                context.Products.AddRange(products);
                context.SaveChanges();
            }
        }
    }

