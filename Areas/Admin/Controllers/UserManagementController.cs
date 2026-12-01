
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.Models;
using RU_ASP_Semester_Project.ViewModels;
using StudentModel = RU_ASP_Semester_Project.Models.Student;
using EmployeeModel = RU_ASP_Semester_Project.Models.Employee;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserManagementController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // DISPLAY ALL USER ACCOUNTS
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var userRoles = new Dictionary<string, string>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = string.Join(", ", roles);
            }

            ViewBag.UserRoles = userRoles;

            return View("~/Areas/Admin/Views/UserManagement/Index.cshtml", users);
        }

        // DISPLAY CREATE USER FORM
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            return View("~/Areas/Admin/Views/UserManagement/Create.cshtml",
                new AdminCreateUsersViewModel());
        }

        // CREATE USER ACCOUNT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminCreateUsersViewModel model)
        {
            await LoadDropdowns();

            if (!ModelState.IsValid)
            {
                return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
            }

            var allowedRoles = new[] { "Student", "Employee", "Admin" };

            if (!allowedRoles.Contains(model.UserType))
            {
                ModelState.AddModelError("UserType", "Please select a valid user type.");
                return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
            }

            if (!await _roleManager.RoleExistsAsync(model.UserType))
            {
                ModelState.AddModelError("UserType", "This role does not exist.");
                return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
            }

            if (model.UserType == "Student")
            {
                if (!model.DateOfBirth.HasValue || !model.ProgramId.HasValue)
                {
                    ModelState.AddModelError("", "Students require a date of birth and academic program.");
                    return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
                }

                if (!await _context.Programs.AnyAsync(p => p.ProgramId == model.ProgramId.Value))
                {
                    ModelState.AddModelError("ProgramId", "Please select a valid academic program.");
                    return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
                }
            }

            if (model.UserType == "Employee")
            {
                if (!model.DateOfBirth.HasValue)
                {
                    ModelState.AddModelError("DateOfBirth", "Employees require a date of birth.");
                    return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
                }

                if (model.DepartmentId.HasValue &&
                    !await _context.Departments.AnyAsync(d => d.DepartmentId == model.DepartmentId.Value))
                {
                    ModelState.AddModelError("DepartmentId", "Please select a valid department.");
                    return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
                }
            }

            if (model.UserType == "Admin" && !model.DateOfBirth.HasValue)
            {
                ModelState.AddModelError("DateOfBirth", "Administrators require a date of birth.");
                return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
            }

            try
            {
                var roleResult = await _userManager.AddToRoleAsync(user, model.UserType);

                if (!roleResult.Succeeded)
                {
                    throw new Exception(string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                }

                if (model.UserType == "Student")
                {
                    var student = new StudentModel
                    {
                        StudentId = user.Id,
                        User = user,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        DateOfBirth = model.DateOfBirth!.Value,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        ProgramId = model.ProgramId
                    };

                    _context.Students.Add(student);
                }
                else if (model.UserType == "Employee")
                {
                    var employee = new EmployeeModel
                    {
                        EmployeeId = user.Id,
                        User = user,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        DateOfBirth = model.DateOfBirth!.Value,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        JobTitle = model.JobTitle,
                        DepartmentId = model.DepartmentId
                    };

                    _context.Employees.Add(employee);
                }
                else if (model.UserType == "Admin")
                {
                    var admin = new Models.Admin
                    {
                        AdminId = user.Id,
                        User = user,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        DateOfBirth = model.DateOfBirth!.Value,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        JobTitle = model.JobTitle,
                        DepartmentId = model.AdminDepartmentId
                    };

                    _context.Admins.Add(admin);
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = model.UserType + " account created successfully.";

                return RedirectToAction(nameof(Create));
            }
            catch (Exception)
            {
                await _userManager.DeleteAsync(user);

                ModelState.AddModelError("",
                    "The account could not be saved. Please check the information and try again.");

                return View("~/Areas/Admin/Views/UserManagement/Create.cshtml", model);
            }
        }

        // DISPLAY ROLE MANAGEMENT PAGE
        [HttpGet]
        public async Task<IActionResult> Roles()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var userRoles = new Dictionary<string, string>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = string.Join(", ", roles);
            }

            ViewBag.UserRoles = userRoles;
            ViewBag.AvailableRoles = new[] { "Student", "Employee", "Admin" };

            return View("~/Areas/Admin/Views/UserManagement/Roles.cshtml", users);
        }

        // CHANGE A USER'S ROLE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRole(string userId, string role)
        {
            var allowedRoles = new[] { "Student", "Employee", "Admin" };

            if (!allowedRoles.Contains(role) ||
                !await _roleManager.RoleExistsAsync(role))
            {
                TempData["ErrorMessage"] = "Please select a valid role.";
                return RedirectToAction(nameof(Roles));
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                TempData["ErrorMessage"] = "User account not found.";
                return RedirectToAction(nameof(Roles));
            }

            if (user.Id == _userManager.GetUserId(User) && role != "Admin")
            {
                TempData["ErrorMessage"] = "You cannot remove your own Admin role.";
                return RedirectToAction(nameof(Roles));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!removeResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Could not update the user's role.";
                return RedirectToAction(nameof(Roles));
            }

            var addResult = await _userManager.AddToRoleAsync(user, role);

            if (!addResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Could not assign the selected role.";
                return RedirectToAction(nameof(Roles));
            }

            TempData["SuccessMessage"] = "User role updated successfully.";

            return RedirectToAction(nameof(Roles));
        }

        // DISPLAY PASSWORD RESET PAGE
        [HttpGet]
        public async Task<IActionResult> ResetPassword()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            return View("~/Areas/Admin/Views/UserManagement/ResetPassword.cshtml", users);
        }

        // RESET A USER'S PASSWORD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            string userId,
            string newPassword,
            string confirmPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                TempData["ErrorMessage"] = "User account not found.";
                return RedirectToAction(nameof(ResetPassword));
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                TempData["ErrorMessage"] = "Please enter a new password.";
                return RedirectToAction(nameof(ResetPassword));
            }

            if (newPassword != confirmPassword)
            {
                TempData["ErrorMessage"] = "The passwords do not match.";
                return RedirectToAction(nameof(ResetPassword));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                newPassword);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    result.Errors.Select(e => e.Description));

                return RedirectToAction(nameof(ResetPassword));
            }

            TempData["SuccessMessage"] = "Password reset successfully.";

            return RedirectToAction(nameof(ResetPassword));
        }
        // LOAD PROGRAM AND DEPARTMENT DROPDOWNS
        private async Task LoadDropdowns()
        {
            ViewBag.Programs = new SelectList(
                await _context.Programs.OrderBy(p => p.ProgramName).ToListAsync(),
                "ProgramId",
                "ProgramName");

            ViewBag.Departments = new SelectList(
                await _context.Departments.OrderBy(d => d.DepartmentName).ToListAsync(),
                "DepartmentId",
                "DepartmentName");
        }
    }
}
