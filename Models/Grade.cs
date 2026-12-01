
using System.ComponentModel.DataAnnotations;

namespace RU_ASP_Semester_Project.Models
{
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }

        public required string StudentId { get; set; }
        public Student? Student { get; set; }

        public required int CourseId { get; set; }
        public Course? Course { get; set; }

        public decimal? NumericGrade { get; set; }

        public string? LetterGrade { get; set; }

        public decimal? GradePoints { get; set; }
    }
}
