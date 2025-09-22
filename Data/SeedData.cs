using ProductInventory.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ProductInventory.Api.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.Users.AnyAsync()) return;

            // Create sample categories
            var cat1 = new Category { Name = "Electronics" };
            var cat2 = new Category { Name = "Home" };
            db.Categories.AddRange(cat1, cat2);

            // Sample product
            var p1 = new Product
            {
                Name = "Wireless Keyboard",
                Description = "Ergonomic wireless keyboard",
                Price = 49.99m,
                Sku = "KB-1001",
                CreatedDate = DateTime.UtcNow
            };
            db.Products.Add(p1);
            db.ProductCategories.Add(new ProductCategory { Product = p1, Category = cat1 });

            // Inventory
            var inv = new Inventory
            {
                Product = p1,
                Quantity = 100,
                WarehouseLocation = "WH-1"
            };
            db.Inventories.Add(inv);

            // Create admin user with hashed password
            var admin = new ApplicationUser
            {
                Email = "admin@local.test",
                Roles = "Administrator",
                CreatedAt = DateTime.UtcNow
            };
            var salt = RandomNumberGenerator.GetBytes(16);
            admin.PasswordSalt = Convert.ToBase64String(salt);
            admin.PasswordHash = Convert.ToBase64String(HashPassword("Admin!234", salt));
            db.Users.Add(admin);

            await db.SaveChangesAsync();
        }

        private static byte[] HashPassword(string password, byte[] salt)
        {
            using var derive = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            return derive.GetBytes(32);
        }
    }
}