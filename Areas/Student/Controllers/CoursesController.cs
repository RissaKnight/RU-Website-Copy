
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using System.Security.Claims;

namespace RU_ASP_Semester_Project.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var courses = await _context.Enrollments
                .Where(e => e.StudentId == userId)
                .Include(e => e.Course)
                .Select(e => e.Course!)
                .ToListAsync();

            return View(
                "~/Areas/Student/Views/Home/Courses/Index.cshtml",
                courses);
        }
    }
}
