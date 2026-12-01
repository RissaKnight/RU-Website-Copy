
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DepartmentModel = RU_ASP_Semester_Project.Models.Department;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DepartmentManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // VIEW ALL DEPARTMENTS
        public async Task<IActionResult> Index(string? searchString)
        {
            var departments = _context.Departments.AsQueryable();

            // SEARCH DEPARTMENTS
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                departments = departments.Where(d =>
                    d.DepartmentName.Contains(searchString) ||
                    (d.DepartmentDescription != null &&
                     d.DepartmentDescription.Contains(searchString)) ||
                    (d.OfficeLocation != null &&
                     d.OfficeLocation.Contains(searchString)) ||
                    (d.Email != null &&
                     d.Email.Contains(searchString))
                );
            }

            var departmentList = await departments
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();

            return View(departmentList);
        }

        // VIEW DEPARTMENT DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Events)
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // DISPLAY CREATE DEPARTMENT FORM
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // SAVE NEW DEPARTMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentModel department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Department created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DISPLAY EDIT DEPARTMENT FORM
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // SAVE EDITED DEPARTMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DepartmentModel department)
        {
            if (id != department.DepartmentId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(department);
            }

            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Department updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE DEPARTMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Events)
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
            {
                return NotFound();
            }

            // CHECK IF DEPARTMENT IS ASSIGNED TO EMPLOYEES
            bool hasEmployees = await _context.Employees
                .AnyAsync(e => e.DepartmentId == id);

            // CHECK IF DEPARTMENT IS USED BY EVENTS
            bool hasEvents = department.Events.Any();

            if (hasEmployees || hasEvents)
            {
                TempData["ErrorMessage"] =
                    "This department cannot be deleted because it is assigned to employees or events.";

                return RedirectToAction(nameof(Index));
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Department deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}