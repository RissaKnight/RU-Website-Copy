
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using CourseModel = RU_ASP_Semester_Project.Models.Course;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CourseManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // VIEW ALL COURSES
        public async Task<IActionResult> Index(string? searchString)
        {
            var courses = _context.Courses
                .Include(c => c.Program)
                .AsQueryable();

            // SEARCH COURSES
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                courses = courses.Where(c =>
                    c.CourseName.Contains(searchString) ||
                    (c.CourseDescription != null &&
                     c.CourseDescription.Contains(searchString)) ||
                    c.Program!.ProgramName.Contains(searchString)
                );
            }

            var courseList = await courses
                .OrderBy(c => c.CourseName)
                .ToListAsync();

            return View(
                "~/Areas/Admin/Views/CourseManagement/Index.cshtml",
                courseList
            );
        }

        // VIEW COURSE DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Program)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // DISPLAY CREATE COURSE FORM
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadPrograms();

            return View();
        }

        // SAVE NEW COURSE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseModel course)
        {
            if (!ModelState.IsValid)
            {
                await LoadPrograms(course.ProgramId);

                return View(course);
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DISPLAY EDIT COURSE FORM
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            await LoadPrograms(course.ProgramId);

            return View(course);
        }

        // SAVE EDITED COURSE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseModel course)
        {
            if (id != course.CourseId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await LoadPrograms(course.ProgramId);

                return View(course);
            }

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE COURSE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // LOAD ACADEMIC PROGRAMS FOR DROPDOWN
        private async Task LoadPrograms(int? selectedProgramId = null)
        {
            ViewBag.Programs = new SelectList(
                await _context.Programs
                    .OrderBy(p => p.ProgramName)
                    .ToListAsync(),
                "ProgramId",
                "ProgramName",
                selectedProgramId
            );
        }
    }
}
