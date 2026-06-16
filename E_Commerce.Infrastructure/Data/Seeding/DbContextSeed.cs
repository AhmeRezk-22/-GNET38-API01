using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Data.Seeding
{
    public static class DbContextSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Only seed if tables are empty
            if (!await context.ProductBrands.AnyAsync())
            {
                var brands = new List<ProductBrand>
                {
                    new() { Name = "Nike" },
                    new() { Name = "Sony" },
                    new() { Name = "Samsung" },
                    new() { Name = "Apple" },
                    new() { Name = "Adidas" }
                };
                await context.ProductBrands.AddRangeAsync(brands);
                await context.SaveChangesAsync();
            }

            if (!await context.ProductTypes.AnyAsync())
            {
                var types = new List<ProductType>
                {
                    new() { Name = "Boards" },
                    new() { Name = "Hats" },
                    new() { Name = "Boots" },
                    new() { Name = "Gloves" },
                    new() { Name = "Accessories" }
                };
                await context.ProductTypes.AddRangeAsync(types);
                await context.SaveChangesAsync();
            }

            if (!await context.Products.AnyAsync())
            {
                var products = new List<Product>
                {
                    new()
                    {
                        Name        = "Nike Air Max",
                        Description = "Premium running shoes with Air Max cushioning technology.",
                        PictureUrl  = "images/products/nike-air-max.jpg",
                        Price       = 180.00m,
                        BrandId     = 1,
                        TypeId      = 3
                    },
                    new()
                    {
                        Name        = "Sony WH-1000XM5",
                        Description = "Industry-leading noise cancelling wireless headphones.",
                        PictureUrl  = "images/products/sony-headphones.jpg",
                        Price       = 350.00m,
                        BrandId     = 2,
                        TypeId      = 5
                    },
                    new()
                    {
                        Name        = "Samsung Galaxy Tab",
                        Description = "High-performance Android tablet with AMOLED display.",
                        PictureUrl  = "images/products/samsung-tab.jpg",
                        Price       = 650.00m,
                        BrandId     = 3,
                        TypeId      = 5
                    },
                    new()
                    {
                        Name        = "Apple AirPods Pro",
                        Description = "Active noise cancellation earbuds with Transparency mode.",
                        PictureUrl  = "images/products/airpods-pro.jpg",
                        Price       = 249.00m,
                        BrandId     = 4,
                        TypeId      = 5
                    },
                    new()
                    {
                        Name        = "Adidas Skateboard Pro",
                        Description = "Professional skateboard deck with reinforced maple wood.",
                        PictureUrl  = "images/products/adidas-skateboard.jpg",
                        Price       = 120.00m,
                        BrandId     = 5,
                        TypeId      = 1
                    },
                    new()
                    {
                        Name        = "Nike Snapback Cap",
                        Description = "Adjustable snapback cap with embroidered Nike logo.",
                        PictureUrl  = "images/products/nike-cap.jpg",
                        Price       = 35.00m,
                        BrandId     = 1,
                        TypeId      = 2
                    }
                };
                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
