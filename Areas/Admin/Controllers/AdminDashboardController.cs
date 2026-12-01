
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.ViewModels;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // CREATE DASHBOARD VIEW MODEL
            var dashboard = new AdminDashboardViewModel();

            // =====================================
            // PENDING APPROVALS
            // =====================================

            dashboard.PendingNewsCount = await _context.News
                .CountAsync(n => n.Status == "Pending");

            dashboard.PendingAnnouncementCount = await _context.Announcements
                .CountAsync(a => a.Status == "Pending");

            dashboard.PendingEventCount = await _context.Events
                .CountAsync(e => e.Status == "Pending");

            // =====================================
            // APPROVED BUT NOT PUBLISHED
            // =====================================

            dashboard.ApprovedNewsCount = await _context.News
                .CountAsync(n => n.Status == "Approved" && !n.IsPublished);

            dashboard.ApprovedAnnouncementCount = await _context.Announcements
                .CountAsync(a => a.Status == "Approved" && !a.IsPublished);

            dashboard.ApprovedEventCount = await _context.Events
                .CountAsync(e => e.Status == "Approved" && !e.IsPublished);

            // =====================================
            // PUBLISHED CONTENT
            // =====================================

            dashboard.PublishedNewsCount = await _context.News
                .CountAsync(n => n.Status == "Approved" && n.IsPublished);

            dashboard.PublishedAnnouncementCount = await _context.Announcements
                .CountAsync(a => a.Status == "Approved" && a.IsPublished);

            dashboard.PublishedEventCount = await _context.Events
                .CountAsync(e => e.Status == "Approved" && e.IsPublished);

            // =====================================
            // UPCOMING EVENTS
            // =====================================

            var currentDate = DateTime.Now;

            dashboard.UpcomingEvents = await _context.Events
                .Where(e => e.Status == "Approved"
                    && e.IsPublished
                    && e.EventStatus == "Scheduled"
                    && e.StartTime >= currentDate)
                .OrderBy(e => e.StartTime)
                .Take(5)
                .ToListAsync();

            dashboard.UpcomingEventsCount = await _context.Events
                .CountAsync(e => e.Status == "Approved"
                    && e.IsPublished
                    && e.EventStatus == "Scheduled"
                    && e.StartTime >= currentDate);

            // =====================================
            // UNIVERSITY TOTALS
            // =====================================

            dashboard.TotalStudents = await _context.Students.CountAsync();

            dashboard.TotalEmployees = await _context.Employees.CountAsync();

            // =====================================
            // RECENT NEWS
            // =====================================

            dashboard.RecentNews = await _context.News
                .OrderByDescending(n => n.SubmittedDate)
                .Take(5)
                .ToListAsync();

            // =====================================
            // RECENT ANNOUNCEMENTS
            // =====================================

            dashboard.RecentAnnouncements = await _context.Announcements
                .OrderByDescending(a => a.SubmittedDate)
                .Take(5)
                .ToListAsync();

            // RETURN DASHBOARD
            return View(
                "~/Areas/Admin/Views/Dashboard/Index.cshtml",
                dashboard
            );
        }
    }
}
