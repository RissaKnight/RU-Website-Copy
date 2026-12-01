
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using ProgramModel = RU_ASP_Semester_Project.Models.Program;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProgramManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProgramManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // VIEW ALL ACADEMIC PROGRAMS
        public async Task<IActionResult> Index(string? searchString)
        {
            var programs = _context.Programs
                .Include(p => p.Department)
                .AsQueryable();

            // SEARCH PROGRAMS
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                programs = programs.Where(p =>
                    p.ProgramName.Contains(searchString) ||
                    (p.ProgramDescription != null &&
                     p.ProgramDescription.Contains(searchString)) ||
                    p.Department!.DepartmentName.Contains(searchString)
                );
            }

            var programList = await programs
                .OrderBy(p => p.ProgramName)
                .ToListAsync();

            return View(
                "~/Areas/Admin/Views/ProgramManagement/Index.cshtml",
                programList
            );
        }

        // VIEW PROGRAM DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var program = await _context.Programs
                .Include(p => p.Department)
                .FirstOrDefaultAsync(p => p.ProgramId == id);

            if (program == null)
            {
                return NotFound();
            }

            return View(program);
        }

        // DISPLAY CREATE PROGRAM FORM
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDepartments();

            return View();
        }

        // SAVE NEW PROGRAM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProgramModel program)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartments(program.DepartmentId);
                return View(program);
            }

            _context.Programs.Add(program);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Academic program created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DISPLAY EDIT PROGRAM FORM
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var program = await _context.Programs
                .FirstOrDefaultAsync(p => p.ProgramId == id);

            if (program == null)
            {
                return NotFound();
            }

            await LoadDepartments(program.DepartmentId);

            return View(program);
        }

        // SAVE EDITED PROGRAM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProgramModel program)
        {
            if (id != program.ProgramId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await LoadDepartments(program.DepartmentId);
                return View(program);
            }

            _context.Programs.Update(program);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Academic program updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE PROGRAM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var program = await _context.Programs
                .Include(p => p.Courses)
                .FirstOrDefaultAsync(p => p.ProgramId == id);

            if (program == null)
            {
                return NotFound();
            }

            // Prevent deletion if courses are assigned
            if (program.Courses.Any())
            {
                TempData["ErrorMessage"] =
                    "This program cannot be deleted because courses are assigned to it.";

                return RedirectToAction(nameof(Index));
            }

            _context.Programs.Remove(program);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Academic program deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // LOAD DEPARTMENTS FOR DROPDOWN
        private async Task LoadDepartments(int? selectedDepartmentId = null)
        {
            ViewBag.Departments = new SelectList(
                await _context.Departments
                    .OrderBy(d => d.DepartmentName)
                    .ToListAsync(),
                "DepartmentId",
                "DepartmentName",
                selectedDepartmentId
            );
        }
    }
}
