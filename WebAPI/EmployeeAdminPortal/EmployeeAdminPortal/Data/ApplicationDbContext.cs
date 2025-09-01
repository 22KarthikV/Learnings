using EmployeeAdminPortal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdminPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        //Create the constructor
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        //Lets create the tables , 

        public DbSet<Employee> Employees { get; set; }

        

    }
}
