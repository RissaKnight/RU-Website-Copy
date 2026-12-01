
using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class AdminDashboardViewModel
    {
        // PENDING APPROVALS
        public int PendingNewsCount { get; set; }
        public int PendingAnnouncementCount { get; set; }
        public int PendingEventCount { get; set; }

        public int TotalPendingApprovals =>
            PendingNewsCount +
            PendingAnnouncementCount +
            PendingEventCount;

        // APPROVED BUT NOT PUBLISHED
        public int ApprovedNewsCount { get; set; }
        public int ApprovedAnnouncementCount { get; set; }
        public int ApprovedEventCount { get; set; }

        public int TotalApprovedContent =>
            ApprovedNewsCount +
            ApprovedAnnouncementCount +
            ApprovedEventCount;

        // PUBLISHED CONTENT
        public int PublishedNewsCount { get; set; }
        public int PublishedAnnouncementCount { get; set; }
        public int PublishedEventCount { get; set; }

        public int TotalPublishedContent =>
            PublishedNewsCount +
            PublishedAnnouncementCount +
            PublishedEventCount;

        // UPCOMING EVENTS
        public int UpcomingEventsCount { get; set; }

        // UNIVERSITY TOTALS
        public int TotalStudents { get; set; }
        public int TotalEmployees { get; set; }

        // RECENT CONTENT
        public List<News> RecentNews { get; set; } = new();
        public List<Announcement> RecentAnnouncements { get; set; } = new();
        public List<Event> UpcomingEvents { get; set; } = new();
    }
}
