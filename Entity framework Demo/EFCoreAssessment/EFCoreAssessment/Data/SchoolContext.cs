using EFCoreAssessment.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFCoreAssessment.Entities;

namespace EFCoreAssessment.Data
{
    public class SchoolContext : DbContext
    {
        public DbSet<StudentEnrollment> StudentEnrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MySchoolDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentEnrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);
                entity.Property(e => e.EnrollmentDate).IsRequired();
                entity.Property(e => e.Grade).HasColumnType("decimal(5,2)");
            });
        }
    }
}
