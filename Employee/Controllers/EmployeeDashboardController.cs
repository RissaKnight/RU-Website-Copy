using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.ViewModels;
using System.Security.Claims;

namespace RU_ASP_Semester_Project.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class EmployeeDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get the ID of the currently logged-in user
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Find the matching employee record
            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == userId);

            // Make sure an employee record exists
            if (employee == null)
            {
                return NotFound("Employee record could not be found.");
            }

            // Get approved, published announcements that have not expired
            var announcements = await _context.Announcements
                .Where(a => a.IsPublished
                    && a.Status == "Approved"
                    && (a.ExpirationDate == null
                        || a.ExpirationDate >= DateTime.Now))
                .OrderByDescending(a => a.PublishedDate)
                .ToListAsync();

            // Get upcoming, published events that have not expired
            var events = await _context.Events
                .Where(e => e.IsPublished
                    && e.Status == "Approved"
                    && e.EventStatus == "Scheduled"
                    && e.StartTime >= DateTime.Now
                    && (e.ExpirationDate == null
                        || e.ExpirationDate >= DateTime.Now)
                    && (e.Audience == "All"
                        || e.Audience == "Employees"))
                .OrderBy(e => e.StartTime)
                .ToListAsync();

            // Get published news that has not expired
            var news = await _context.News
                .Where(n => n.IsPublished
                    && n.Status == "Approved"
                    && (n.ExpirationDate == null
                        || n.ExpirationDate >= DateTime.Now))
                .OrderByDescending(n => n.PublishedDate)
                .ToListAsync();

            // Create the dashboard ViewModel
            var viewModel = new EmployeeDashboardViewModel
            {
                Employee = employee,
                Announcements = announcements,
                Events = events,
                News = news
            };

            // Display the dashboard
            return View(
                "~/Areas/Employee/Views/Dashboard/Index.cshtml",
                viewModel);
        }
    }
}