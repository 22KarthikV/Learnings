using Microsoft.EntityFrameworkCore;
using StudentManagement.ConsoleApp.Entities;
using StudentManagement.ConsoleApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StudentManagement.ConsoleApp.Data
{
    public class StudentContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSqlLocaldb;Initial Catalog=StudentManagementDB;Integrated Security=True;");

        }
    }
}
