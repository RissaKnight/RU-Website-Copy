
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using EmployeeModel = RU_ASP_Semester_Project.Models.Employee;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeeManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public EmployeeManagementController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // VIEW ALL EMPLOYEES
        public async Task<IActionResult> Index(string? searchString)
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            // SEARCH EMPLOYEES
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                employees = employees.Where(e =>
                    e.EmployeeId.Contains(searchString) ||
                    e.FirstName.Contains(searchString) ||
                    (e.LastName != null &&
                     e.LastName.Contains(searchString)) ||
                    (e.Email != null &&
                     e.Email.Contains(searchString)) ||
                    (e.JobTitle != null &&
                     e.JobTitle.Contains(searchString))
                );
            }

            var employeeList = await employees
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .ToListAsync();

            return View(employeeList);
        }

        // VIEW EMPLOYEE DETAILS
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }


        // DISPLAY EDIT EMPLOYEE FORM
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.Departments = new SelectList(
                await _context.Departments
                    .OrderBy(d => d.DepartmentName)
                    .ToListAsync(),
                "DepartmentId",
                "DepartmentName",
                employee.DepartmentId);

            return View(employee);
        }

        // SAVE EDITED EMPLOYEE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EmployeeModel employee)
        {
            if (id != employee.EmployeeId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(
                    await _context.Departments
                        .OrderBy(d => d.DepartmentName)
                        .ToListAsync(),
                    "DepartmentId",
                    "DepartmentName",
                    employee.DepartmentId);

                return View(employee);
            }

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE EMPLOYEE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound();
            }

            // FIND IDENTITY LOGIN ACCOUNT
            var identityUser = await _userManager.FindByIdAsync(id);

            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // DELETE EMPLOYEE PROFILE
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                // DELETE IDENTITY LOGIN ACCOUNT
                if (identityUser != null)
                {
                    var result = await _userManager.DeleteAsync(identityUser);

                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync();

                        TempData["ErrorMessage"] =
                            "The employee account could not be deleted.";

                        return RedirectToAction(nameof(Index));
                    }
                }

                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    "Employee account deleted successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["ErrorMessage"] =
                    "An error occurred while deleting the employee.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
}
