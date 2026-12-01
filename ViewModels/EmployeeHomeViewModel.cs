
using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class EmployeeHomeViewModel
    {
        public List<Announcement> Announcements { get; set; } = new();

        public List<Blog> Blogs { get; set; } = new();

        public List<Event> Events { get; set; } = new();

        public List<News> News { get; set; } = new();
    }
}
