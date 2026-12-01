
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.ViewModels;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminHomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminHomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var announcements = await _context.Announcements
                .Where(a => a.IsPublished &&
                    a.Status == "Approved" &&
                    (a.ExpirationDate == null ||
                    a.ExpirationDate >= DateTime.Now))
                .OrderByDescending(a => a.PublishedDate)
                .Take(4)
                .ToListAsync();

            var blogs = await _context.Blogs
                .OrderByDescending(b => b.BlogId)
                .Take(4)
                .ToListAsync();

            var events = await _context.Events
                .Include(e => e.EventLocation)
                .Include(e => e.EventDepartment)
                .Where(e => e.IsPublished &&
                    e.Status == "Published" &&
                    e.EndTime >= DateTime.Now)
                .OrderBy(e => e.StartTime)
                .Take(10)
                .ToListAsync();

            var news = await _context.News
                .Where(n => n.IsPublished &&
                    n.Status == "Approved")
                .OrderByDescending(n => n.PublishedDate)
                .Take(4)
                .ToListAsync();

            var homeViewModel = new AdminHomeViewModel
            {
                Announcements = announcements,
                Blogs = blogs,
                Events = events,
                News = news
            };

            return View(
                "~/Areas/Admin/Views/Home/MainPage/Index.cshtml",
                homeViewModel
            );
        }
    }
}
