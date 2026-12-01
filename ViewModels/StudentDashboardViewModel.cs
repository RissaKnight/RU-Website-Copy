using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class StudentDashboardViewModel
    {
        public Student? Student { get; set; }

        public List<Announcement> Announcements { get; set; } = new();

        public List<Course> EnrolledCourses { get; set; } = new();
    }
}