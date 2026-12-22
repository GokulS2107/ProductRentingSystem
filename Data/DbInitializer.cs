using MongoDB.Driver;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(MongoDbContext db)
    {
        // Seed Admin
        if (await db.Users.CountDocumentsAsync(_ => true) == 0)
        {
            var admin = new ApplicationUser
            {
                FullName = "System Admin",
                Email = "admin@rentit.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                PhoneNumber = "0000000000",
                Role = "Admin",
                IsActive = true,
                IsApproved = true
            };
            await db.Users.InsertOneAsync(admin);

            var owner = new ApplicationUser
            {
                FullName = "John Owner",
                Email = "owner@rentit.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Owner@123"),
                PhoneNumber = "1111111111",
                Role = "Owner",
                IsActive = true,
                IsApproved = true
            };
            await db.Users.InsertOneAsync(owner);

            var customer = new ApplicationUser
            {
                FullName = "Jane Customer",
                Email = "customer@rentit.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
                PhoneNumber = "2222222222",
                Role = "Customer",
                IsActive = true,
                IsApproved = true
            };
            await db.Users.InsertOneAsync(customer);
        }

        // Seed Categories
        if (await db.Categories.CountDocumentsAsync(_ => true) == 0)
        {
            var categories = new List<Category>
            {
                new() { Name = "Electronics", Description = "Laptops, cameras, drones and gadgets", Icon = "bi-laptop" },
                new() { Name = "Furniture", Description = "Chairs, tables and home furniture", Icon = "bi-house-door" },
                new() { Name = "Vehicles", Description = "Cars, bikes and scooters", Icon = "bi-car-front" },
                new() { Name = "Sports", Description = "Bicycles, camping gear and equipment", Icon = "bi-bicycle" },
                new() { Name = "Tools", Description = "Power tools and construction equipment", Icon = "bi-tools" },
                new() { Name = "Party & Events", Description = "Sound systems, lights and decorations", Icon = "bi-music-note-beamed" }
            };
            await db.Categories.InsertManyAsync(categories);
        }

        // Seed Products
        if (await db.Products.CountDocumentsAsync(_ => true) == 0)
        {
            var owner = await db.Users.Find(u => u.Role == "Owner").FirstOrDefaultAsync();
            var categories = await db.Categories.Find(_ => true).ToListAsync();
            if (owner != null && categories.Count > 0)
            {
                var products = new List<Product>
                {
                    new()
                    {
                        Title = "MacBook Pro 16 inch M3",
                        Description = "High-performance laptop perfect for professionals, designers and developers. Includes charger and bag.",
                        CategoryId = categories[0].Id,
                        OwnerId = owner.Id,
                        PricePerDay = 45,
                        PricePerWeek = 250,
                        PricePerMonth = 900,
                        SecurityDeposit = 500,
                        ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=800",
                        Location = "New York, USA",
                        IsApproved = true,
                        StockQuantity = 3
                    },
                    new()
                    {
                        Title = "Sony A7 III Mirrorless Camera",
                        Description = "Professional full-frame camera with 24MP sensor. Perfect for photography and videography.",
                        CategoryId = categories[0].Id,
                        OwnerId = owner.Id,
                        PricePerDay = 55,
                        PricePerWeek = 300,
                        SecurityDeposit = 400,
                        ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?w=800",
                        Location = "Los Angeles, USA",
                        IsApproved = true,
                        StockQuantity = 2
                    },
                    new()
                    {
                        Title = "Herman Miller Aeron Chair",
                        Description = "Ergonomic office chair for ultimate comfort. Perfect for home office setup.",
                        CategoryId = categories[1].Id,
                        OwnerId = owner.Id,
                        PricePerDay = 12,
                        PricePerWeek = 70,
                        PricePerMonth = 250,
                        SecurityDeposit = 100,
                        ImageUrl = "https://images.unsplash.com/photo-1580480055273-228ff5388ef8?w=800",
                        Location = "Chicago, USA",
                        IsApproved = true,
                        StockQuantity = 5
                    },
                    new()
                    {
                        Title = "DJI Mavic 3 Drone",
                        Description = "4K professional drone with Hasselblad camera. Includes extra batteries and carrying case.",
                        CategoryId = categories[0].Id,
                        OwnerId = owner.Id,
                        PricePerDay = 60,
                        PricePerWeek = 350,
                        SecurityDeposit = 600,
                        ImageUrl = "https://images.unsplash.com/photo-1508444845599-5c89863b1c44?w=800",
                        Location = "Miami, USA",
                        IsApproved = true,
                        StockQuantity = 2
                    },
                    new()
                    {
                        Title = "Electric Scooter - Xiaomi Pro 2",
                        Description = "Fast and efficient electric scooter. Range 45km, perfect for city commuting.",
                        CategoryId = categories[2].Id,
                        OwnerId = owner.Id,
                        PricePerDay = 18,
                        PricePerWeek = 95,
                        SecurityDeposit = 150,
                        ImageUrl = "https://images.unsplash.com/photo-1558981806-ec527fa84c39?w=800",
                        Location = "San Francisco, USA",
                        IsApproved = true,
                        StockQuantity = 4
                    },
                    new()
                    {
                        Title = "Professional DSLR Camera Kit",
                        Description = "Canon EOS R5 with 24-70mm lens. Great for events and weddings.",
                        CategoryId = categories[0].Id,
                        OwnerId = owner.Id,
                        PricePerDay = 70,
                        PricePerWeek = 400,
                        SecurityDeposit = 500,
                        ImageUrl = "https://images.unsplash.com/photo-1502920917128-1aa500764cbd?w=800",
                        Location = "Boston, USA",
                        IsApproved = true,
                        StockQuantity = 2
                    }
                };
                await db.Products.InsertManyAsync(products);
            }
        }
    }
}