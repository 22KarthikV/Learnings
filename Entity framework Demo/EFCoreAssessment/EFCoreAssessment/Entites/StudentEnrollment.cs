using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssessment.Entities

{
    public class StudentEnrollment
    {
        
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set; }

        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
        public decimal? Grade { get; set; }
    }
}
