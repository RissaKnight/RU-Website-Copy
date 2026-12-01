
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RU_ASP_Semester_Project.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            // ADMIN
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction(
                    "Index",
                    "AdminDashboard",
                    new { area = "Admin" });
            }

            // EMPLOYEE
            if (User.IsInRole("Employee"))
            {
                return RedirectToAction(
                    "Index",
                    "EmployeeDashboard",
                    new { area = "Employee" });
            }

            // STUDENT
            if (User.IsInRole("Student"))
            {
                return RedirectToAction(
                    "Index",
                    "StudentDashboard",
                    new { area = "Student" });
            }

            return Forbid();
        }
    }
}
