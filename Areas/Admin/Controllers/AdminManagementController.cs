
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using AdminModel = RU_ASP_Semester_Project.Models.Admin;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public AdminManagementController(
         ApplicationDbContext context,
         UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // VIEW ALL ADMINISTRATORS
        public async Task<IActionResult> Index(string? searchString)
        {
            var administrators = _context.Admins.AsQueryable();

            // SEARCH ADMINISTRATORS
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                administrators = administrators.Where(a =>
                    a.AdminId.Contains(searchString) ||
                    a.FirstName.Contains(searchString) ||
                    (a.LastName != null &&
                     a.LastName.Contains(searchString)) ||
                    (a.Email != null &&
                     a.Email.Contains(searchString)) ||
                    (a.JobTitle != null &&
                     a.JobTitle.Contains(searchString))
                );
            }

            var administratorList = await administrators
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToListAsync();

            return View("~/Areas/Admin/Views/AdminManagement/Index.cshtml", administratorList);
        }

        // VIEW ADMINISTRATOR DETAILS
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var administrator = await _context.Admins
                .FirstOrDefaultAsync(a => a.AdminId == id);

            if (administrator == null)
            {
                return NotFound();
            }

            return View("~/Areas/Admin/Views/AdminManagement/Details.cshtml", administrator);
        }

        // DISPLAY EDIT ADMINISTRATOR FORM
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var administrator = await _context.Admins
                .FirstOrDefaultAsync(a => a.AdminId == id);

            if (administrator == null)
            {
                return NotFound();
            }

            return View("~/Areas/Admin/Views/AdminManagement/Edit.cshtml", administrator);
        }

        // SAVE EDITED ADMINISTRATOR
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, AdminModel administrator)
        {
            if (id != administrator.AdminId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View("~/Areas/Admin/Views/AdminManagement/Edit.cshtml", administrator);
            }

            _context.Admins.Update(administrator);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE ADMINISTRATOR
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // PREVENT ADMINISTRATORS FROM DELETING THEMSELVES
            var currentUserId = _userManager.GetUserId(User);

            if (id == currentUserId)
            {
                TempData["ErrorMessage"] =
                    "You cannot delete your own administrator account.";

                return RedirectToAction(nameof(Index));
            }

            var administrator = await _context.Admins
                .FirstOrDefaultAsync(a => a.AdminId == id);

            if (administrator == null)
            {
                return NotFound();
            }

            var identityUser = await _userManager.FindByIdAsync(id);

            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // DELETE ADMINISTRATOR PROFILE
                _context.Admins.Remove(administrator);
                await _context.SaveChangesAsync();

                // DELETE IDENTITY LOGIN ACCOUNT
                if (identityUser != null)
                {
                    var result = await _userManager.DeleteAsync(identityUser);

                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync();

                        TempData["ErrorMessage"] =
                            "The administrator account could not be deleted.";

                        return RedirectToAction(nameof(Index));
                    }
                }

                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    "Administrator account deleted successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["ErrorMessage"] =
                    "An error occurred while deleting the administrator.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
}