using Microsoft.EntityFrameworkCore;
using AsyncWebAPI.Models;
namespace AsyncWebAPI
{
    public class ApplicationDbContext : DbContext
    {
        

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }


        public DbSet<Book> Books { get; set; }
    }
}
