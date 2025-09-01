using GroceryStore.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStore.Infrastructure.Data
{
    public class GroceryStoreDbContext : DbContext
    {

        public GroceryStoreDbContext(DbContextOptions<GroceryStoreDbContext> options) : base(options)
        {
        }

        //create Tables
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            //Seeding the data here

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    CategoryName="Fruits"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName="Vegetables"
                }
                );

            modelBuilder.Entity<Supplier>().HasData(

                new Supplier
                {
                    SupplierId = 1,
                    SupplierName= "FreshFruits",
                    SupplierEmail = "freshfruits@example.com"
                },

                new Supplier
                {
                    SupplierId = 2,
                    SupplierName = "FreshVeggies",
                    SupplierEmail = "freshveggies@example.com"
                }
                );

            modelBuilder.Entity<Product>().
                HasData(

                new Product
                {
                    ProductId = 1,
                    ProductName = "Apple",
                    Price = 200,
                    CategoryId = 1,
                    SupplierId = 1
                },
                new Product
                {
                    ProductId = 2,
                    ProductName = "Orange",
                    Price = 100,
                    CategoryId = 1,
                    SupplierId = 1
                },
                
                new Product
                {
                    ProductId = 3,
                    ProductName = "Onion",
                    Price = 70,
                    CategoryId = 2,
                    SupplierId = 2
                }
                );
        }
    }
}
