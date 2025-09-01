using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductCatalogue.ConsoleApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalogue.ConsoleApp.DataAccess
{
    public class ProductsDBContext : DbContext
    {
        //Mapping to the DB
        //Method to do this is - over riding the virtual methods -- override OnConfiguration()

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            //optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information); --> to view the conversion script
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MyProductsDB2024;Integrated Security=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasKey(e => e.ProductID);
        }

        //Mapping to the table
        //We have to create the properties

        public DbSet<Product> Products { get; set; }




    }


}
