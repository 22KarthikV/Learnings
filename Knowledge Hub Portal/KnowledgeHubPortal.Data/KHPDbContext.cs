using KnowledgeHubPortal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnowledgeHubPortal.Data
{
    internal class KHPDbContext : DbContext //The object should be restricted to just withing the 
    {

        public KHPDbContext()
        {
            
        }
        //mapping the database
        //client can configure the connection layer
        public KHPDbContext(DbContextOptions<KHPDbContext> options): base(options)
        {
            //Can be used by MVC / Web API project to provide these options
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //give option to use the connection string if it is not configured by user

            if(!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source = (localdb)\\mssqllocaldb; Initial Catalog = MyKHPDb; Integrated Security = True ; Encrypt = True");
            }
        }

        //mappping the table
        public DbSet<Category> Categories { get; set; }
    }
}
