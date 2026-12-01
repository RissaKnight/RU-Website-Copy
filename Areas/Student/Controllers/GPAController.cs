
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using System.Security.Claims;

namespace RU_ASP_Semester_Project.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class GPAController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GPAController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var grades = await _context.Grades
                .Where(g => g.StudentId == userId)
                .Include(g => g.Course)
                .ToListAsync();

            var gradePoints = grades
                .Where(g => g.GradePoints.HasValue)
                .Select(g => g.GradePoints!.Value)
                .ToList();

            ViewBag.GPA = gradePoints.Any()
                ? gradePoints.Average()
                : (decimal?)null;

            return View(
                "~/Areas/Student/Views/Home/GPA/Index.cshtml",
                grades);
        }
    }
}
