
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Models;
using RU_ASP_Semester_Project.ViewModels;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AnnouncementManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnnouncementManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // VIEW PENDING ANNOUNCEMENTS
        public async Task<IActionResult> Index()
        {
            var announcements = await _context.Announcements
                .Where(a => a.Status == "Pending")
                .OrderByDescending(a => a.SubmittedDate)
                .ToListAsync();

            return View(announcements);
        }

        // DISPLAY CREATE ANNOUNCEMENT FORM
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE NEW ANNOUNCEMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Announcement announcement)
        {
            if (!ModelState.IsValid)
            {
                return View(announcement);
            }

            announcement.AnnouncementId = Guid.NewGuid().ToString();
            announcement.SubmittedBy = User.Identity?.Name;
            announcement.SubmittedDate = DateTime.Now;
            announcement.ApprovedBy = User.Identity?.Name;
            announcement.ApprovedDate = DateTime.Now;
            announcement.Status = "Approved";
            announcement.IsPublished = false;

            _context.Announcements.Add(announcement);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Announcement created successfully.";

            return RedirectToAction(nameof(Approved));
        }

        // VIEW INDIVIDUAL ANNOUNCEMENT
        public async Task<IActionResult> Details(string id)
        {
            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return NotFound();
            }

            return View(announcement);
        }


        // DISPLAY EDIT ANNOUNCEMENT FORM
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return NotFound();
            }

            if (announcement == null)
            {
                return BadRequest();
            }

            return View(announcement);
        }

        // SAVE UPDATED/EDITED ANNOUNCEMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Announcement updatedAnnouncement)
        {
            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return NotFound();
            }


            if (!ModelState.IsValid)
            {
                return View(announcement);
            }

            // Update only the editable fields
            announcement.Title = updatedAnnouncement.Title;
            announcement.Content = updatedAnnouncement.Content;
            announcement.ExpirationDate = updatedAnnouncement.ExpirationDate;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Announcement updated successfully.";

            return RedirectToAction(nameof(Details), new { id = announcement.AnnouncementId });
        }


        // VIEW APPROVED ANNOUNCEMENTS WAITING TO BE PUBLISHED
        public async Task<IActionResult> Approved()
        {
            var announcements = await _context.Announcements
                .Where(a => a.Status == "Approved" && !a.IsPublished)
                .OrderByDescending(a => a.ApprovedDate)
                .ToListAsync();

            return View(announcements);
        }

        // VIEW PUBLISHED ANNOUNCEMENTS
        public async Task<IActionResult> Published()
        {
            var today = DateTime.Today;

            var announcements = await _context.Announcements
                .Where(a => a.Status == "Approved"
                            && a.IsPublished
                            && (a.ExpirationDate == null ||
                                a.ExpirationDate.Value.Date >= today))
                .OrderByDescending(a => a.PublishedDate)
                .ToListAsync();

            return View(announcements);
        }

        // VIEW EXPIRED ANNOUNCEMENTS
        public async Task<IActionResult> Expired()
        {
            var today = DateTime.Today;

            var announcements = await _context.Announcements
                .Where(a => a.ExpirationDate.HasValue &&
                            a.ExpirationDate.Value < today)
                .OrderByDescending(a => a.ExpirationDate)
                .ToListAsync();

            return View(announcements);
        }

        // APPROVE ANNOUNCEMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(string id)
        {
            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return NotFound();
            }

            announcement.Status = "Approved";
            announcement.ApprovedBy = User.Identity?.Name;
            announcement.ApprovedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Announcement approved successfully.";

            return RedirectToAction(nameof(Index));
        }

        // REJECT ANNOUNCEMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(string id)
        {
            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return NotFound();
            }

            announcement.Status = "Rejected";
            announcement.IsPublished = false;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Announcement rejected.";

            return RedirectToAction(nameof(Index));
        }

        // PUBLISH APPROVED ANNOUNCEMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(string id)
        {
            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return NotFound();
            }

            if (announcement.Status != "Approved")
            {
                return BadRequest();
            }

            announcement.IsPublished = true;
            announcement.PublishedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Announcement published successfully.";

            return RedirectToAction(nameof(Approved));
        }
    }
}
