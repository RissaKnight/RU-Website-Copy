
using System.ComponentModel.DataAnnotations;

namespace RU_ASP_Semester_Project.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        // Student information
        public required string StudentId { get; set; }
        public Student? Student { get; set; }

        // Course information
        public required int CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
