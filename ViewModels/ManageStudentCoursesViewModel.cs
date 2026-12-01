
using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class ManageStudentCoursesViewModel
    {
        public string StudentId { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string? ProgramName { get; set; }

        public List<CourseSelectionViewModel> Courses { get; set; } = new();
    }

    public class CourseSelectionViewModel
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public bool IsSelected { get; set; }
    }
}
