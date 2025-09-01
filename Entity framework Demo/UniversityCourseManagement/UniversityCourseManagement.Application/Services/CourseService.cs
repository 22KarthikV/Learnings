using UniversityCourseManagement.Domain.Entities;
using UniversityCourseManagement.Infrastructure.Data;

namespace UniversityCourseManagement.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly UniversityContext _context;

        public CourseService(UniversityContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetCoursesWithAverageGradesAsync()
        {
            var courses = await _context.Courses
                .Include(c => c.Enrollments)
                .ToListAsync();

            foreach (var course in courses)
            {
                course.AverageGrade = CalculateAverageGrade(course);
            }

            return courses;
        }

        private double? CalculateAverageGrade(Course course)
        {
            var gradeValues = course.Enrollments
                .Where(e => e.Grade.HasValue)
                .Select(e => (double)e.Grade.Value)
                .ToList();

            if (!gradeValues.Any())
            {
                return null;
            }

            return gradeValues.Average();
        }
    }

    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetCoursesWithAverageGradesAsync();
    }
}
