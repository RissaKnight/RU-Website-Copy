
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.ViewModels;
using System.Security.Claims;

namespace RU_ASP_Semester_Project.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class StudentDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get the ID of the currently logged-in user
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Find the matching student record
            var student = await _context.Students
                .Include(s => s.Program)
                .ThenInclude(p => p!.Department)
                .FirstOrDefaultAsync(s => s.StudentId == userId);

            // Make sure a student record exists
            if (student == null)
            {
                return NotFound("Student record could not be found.");
            }

            // Get the courses this student is enrolled in
            var enrolledCourses = await _context.Enrollments
                .Where(e => e.StudentId == userId)
                .Include(e => e.Course)
                .Select(e => e.Course!)
                .ToListAsync();

            // Get published announcements for students
            var announcements = await _context.Announcements
                .Where(a => a.IsPublished
                    && a.Status == "Approved"
                    && (a.ExpirationDate == null
                        || a.ExpirationDate >= DateTime.Now))
                .OrderByDescending(a => a.PublishedDate)
                .ToListAsync();

            // Create the dashboard ViewModel
            var viewModel = new StudentDashboardViewModel
            {
                Student = student,
                EnrolledCourses = enrolledCourses,
                Announcements = announcements
            };

            // Display the dashboard
            return View(
                "~/Areas/Student/Views/Dashboard/Index.cshtml",
                viewModel);
        }
    }
}
