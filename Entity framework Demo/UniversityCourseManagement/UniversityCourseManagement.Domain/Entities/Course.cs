using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityCourseManagement.Domain.Entities
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public int Credits { get; set; }

        public int DepartmentId { get; set; }


        [NotMapped]
        public double? AverageGrade { get; set; }

        // Navigation properties
        public Department Department { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
