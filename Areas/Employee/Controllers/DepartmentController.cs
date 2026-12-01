using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get the ID of the logged-in employee.
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            // Find the employee and load their department.
            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == userId);

            if (employee == null)
            {
                return NotFound("Employee profile was not found.");
            }

            if (employee.Department == null)
            {
                return NotFound("No department is assigned to your employee profile.");
            }

            return View(
                "~/Areas/Employee/Views/Department/Index.cshtml",
                employee.Department);
        }
    }
}