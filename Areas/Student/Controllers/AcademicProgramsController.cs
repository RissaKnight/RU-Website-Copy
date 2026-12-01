
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using System.Security.Claims;

namespace RU_ASP_Semester_Project.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class AcademicProgramsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcademicProgramsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Students
                .Include(s => s.Program)
                .ThenInclude(p => p!.Department)
                .FirstOrDefaultAsync(s => s.StudentId == userId);

            if (student == null)
            {
                return NotFound("Student record could not be found.");
            }

            return View(
                "~/Areas/Student/Views/Home/AcademicPrograms/Index.cshtml",
                student);
        }
    }
}
