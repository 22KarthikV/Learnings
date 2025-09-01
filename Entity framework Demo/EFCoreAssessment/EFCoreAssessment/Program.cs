using EFCoreAssessment.Data;
using EFCoreAssessment.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAssessment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                /*// Create
                var newEnrollment = new StudentEnrollment
                {
                    StudentId = 2,
                    CourseId = 1,
                    EnrollmentDate = DateTime.Now,
                    Grade = 92.4m
                };
                context.StudentEnrollments.Add(newEnrollment);
                context.SaveChanges();
                Console.WriteLine("New enrollment added.");*/

                /*// Read
                var enrollments = context.StudentEnrollments.ToList();
                Console.WriteLine("All enrollments:");
                foreach (var enrollment in enrollments)
                {
                    Console.WriteLine($"ID: {enrollment.EnrollmentId}, Student: {enrollment.StudentId}, Course: {enrollment.CourseId}, Grade: {enrollment.Grade}");
                }*/

                /*// Update
                var enrollmentToUpdate = context.StudentEnrollments.First();
                enrollmentToUpdate.Grade = 90.0m;
                context.SaveChanges();
                Console.WriteLine("Enrollment updated.");*/

                /* // Delete
                 var enrollmentToDelete = context.StudentEnrollments.Last();
                 context.StudentEnrollments.Remove(enrollmentToDelete);
                 context.SaveChanges();
                 Console.WriteLine("Enrollment deleted.");*/

                // LINQ query
               /* var highGradeEnrollments = context.StudentEnrollments
                    .Where(e => e.Grade > 80)
                    .OrderByDescending(e => e.EnrollmentDate)
                    .ToList();

                Console.WriteLine("High grade enrollments:");
                foreach (var enrollment in highGradeEnrollments)
                {
                    Console.WriteLine($"ID: {enrollment.EnrollmentId}, Grade: {enrollment.Grade}, Date: {enrollment.EnrollmentDate}");
                }*/

                // Validation test
                try
                {
                    var invalidEnrollment = new StudentEnrollment
                    {
                        StudentId = 1,
                        CourseId = 1,
                        Grade = 100 // Invalid grade
                    };
                    context.StudentEnrollments.Add(invalidEnrollment);
                    context.SaveChanges();
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine("Validation error: " + ex.InnerException.Message);
                }
            }
        }
    }
}
