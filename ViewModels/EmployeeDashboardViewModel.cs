using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class EmployeeDashboardViewModel
    {
        public Employee? Employee { get; set; }
        public IEnumerable<Announcement> Announcements { get; set; }
            = new List<Announcement>();

        public IEnumerable<Event> Events { get; set; }
            = new List<Event>();

        public IEnumerable<News> News { get; set; }
            = new List<News>();
    }
}