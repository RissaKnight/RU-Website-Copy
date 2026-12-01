
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using System.Security.Claims;

namespace RU_ASP_Semester_Project.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get the currently logged-in student's ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Find the student's profile
            var student = await _context.Students
                .Include(s => s.Program)
                .ThenInclude(p => p!.Department)
                .FirstOrDefaultAsync(s => s.StudentId == userId);

            // Make sure a student record exists
            if (student == null)
            {
                return NotFound("Student profile could not be found.");
            }

            return View(
                "~/Areas/Student/Views/Home/Profile/Index.cshtml",
                student);
        }
    }
}
