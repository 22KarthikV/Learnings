using ECommerce.Products.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Products.API.Data
{
    public class ProductsDbContext : DbContext
    {
        public ProductsDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Laptop", Price = 999.99m, Inventory = 10 },
                new Product { ProductId = 2, Name = "Smartphone", Price = 599.99m, Inventory = 20 },
                new Product { ProductId = 3, Name = "Tablet", Price = 399.99m, Inventory = 15 },
                new Product { ProductId = 4, Name = "Smartwatch", Price = 199.99m, Inventory = 30 },
                new Product { ProductId = 5, Name = "Headphones", Price = 149.99m, Inventory = 50 }
            );
        }
    }
}
