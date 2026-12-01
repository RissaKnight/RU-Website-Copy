
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.ViewModels;
using RU_ASP_Semester_Project.Models;
using StudentModel = RU_ASP_Semester_Project.Models.Student;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class StudentManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // VIEW ALL STUDENTS
        public async Task<IActionResult> Index(string? searchString)
        {
            var students = _context.Students
                .Include(s => s.Program)
                .AsQueryable();

            // SEARCH STUDENTS
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                students = students.Where(s =>
                    s.StudentId.Contains(searchString) ||
                    s.FirstName.Contains(searchString) ||
                    (s.LastName != null &&
                     s.LastName.Contains(searchString)) ||
                    (s.Email != null &&
                     s.Email.Contains(searchString))
                );
            }

            var studentList = await students
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .ToListAsync();



            return View(studentList);
        }


        // VIEW STUDENT DETAILS
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Program)
                    .ThenInclude(p => p!.Department)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // DISPLAY EDIT STUDENT FORM
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            ViewBag.Programs = new SelectList(
                await _context.Programs.OrderBy(p => p.ProgramName).ToListAsync(),
                "ProgramId",
                "ProgramName",
                student.ProgramId);

            return View(student);
        }

        // SAVE EDITED STUDENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, StudentModel student)
        {
            if (id != student.StudentId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Programs = new SelectList(
                    await _context.Programs.OrderBy(p => p.ProgramName).ToListAsync(),
                    "ProgramId",
                    "ProgramName",
                    student.ProgramId);

                return View(student);
            }

            _context.Students.Update(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // DELETE STUDENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    // DISPLAY STUDENT COURSES
        [HttpGet]
        public async Task<IActionResult> ManageCourses(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Program)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            // Get courses belonging to the student's program
            var courses = await _context.Courses
                .Where(c => student.ProgramId != null &&
                            c.ProgramId == student.ProgramId)
                .OrderBy(c => c.CourseName)
                .ToListAsync();

            // Find courses already assigned to this student
            var enrolledCourseIds = await _context.Enrollments
                .Where(e => e.StudentId == id)
                .Select(e => e.CourseId)
                .ToListAsync();

            var viewModel = new ManageStudentCoursesViewModel
            {
                StudentId = student.StudentId,
                StudentName = student.FirstName + " " + student.LastName,
                ProgramName = student.Program?.ProgramName,

                Courses = courses.Select(c => new CourseSelectionViewModel
                {
                    CourseId = c.CourseId,
                    CourseName = c.CourseName,
                    IsSelected = enrolledCourseIds.Contains(c.CourseId)
                }).ToList()
            };

            return View(viewModel);
        }
        // SAVE STUDENT COURSE ASSIGNMENTS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageCourses(
            ManageStudentCoursesViewModel model)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == model.StudentId);

            if (student == null)
            {
                return NotFound();
            }

            // Get courses belonging to the student's program
            var availableCourseIds = await _context.Courses
                .Where(c => student.ProgramId != null &&
                            c.ProgramId == student.ProgramId)
                .Select(c => c.CourseId)
                .ToListAsync();

            // Get selected courses
            var selectedCourseIds = model.Courses
                .Where(c => c.IsSelected)
                .Select(c => c.CourseId)
                .Distinct()
                .ToList();

            // Make sure selected courses belong to the student's program
            if (selectedCourseIds.Any(id => !availableCourseIds.Contains(id)))
            {
                return BadRequest();
            }

            // Get existing enrollments
            var existingEnrollments = await _context.Enrollments
                .Where(e => e.StudentId == model.StudentId)
                .ToListAsync();

            // Remove courses that were unchecked
            var enrollmentsToRemove = existingEnrollments
                .Where(e => !selectedCourseIds.Contains(e.CourseId))
                .ToList();

            _context.Enrollments.RemoveRange(enrollmentsToRemove);

            // Add newly selected courses
            foreach (var courseId in selectedCourseIds)
            {
                bool alreadyEnrolled = existingEnrollments
                    .Any(e => e.CourseId == courseId);

                if (!alreadyEnrolled)
                {
                    _context.Enrollments.Add(new RU_ASP_Semester_Project.Models.Enrollment
                    {
                        StudentId = model.StudentId,
                        CourseId = courseId
                    });
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Student courses updated successfully.";

            return RedirectToAction(nameof(ManageCourses),
                new { id = model.StudentId });
        }


    }
}