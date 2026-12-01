using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.Models;
using RU_ASP_Semester_Project.ViewModels;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EventManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // PENDING EVENTS
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .Include(e => e.EventLocation)
                .Include(e => e.EventDepartment)
                .Where(e => e.Status == "Pending")
                .OrderBy(e => e.StartTime)
                .ToListAsync();

            return View(events);
        }

        // EVENT DETAILS
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campusEvent = await _context.Events
                .Include(e => e.EventLocation)
                .Include(e => e.EventDepartment)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (campusEvent == null)
            {
                return NotFound();
            }

            return View(campusEvent);
        }

        // EDIT EVENT - GET
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campusEvent = await _context.Events
                .Include(e => e.EventLocation)
                .Include(e => e.EventDepartment)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (campusEvent == null)
            {
                return NotFound();
            }

            return View(campusEvent);
        }

        // EDIT EVENT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Event updatedEvent)
        {
            var campusEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (campusEvent == null)
            {
                return NotFound();
            }

            campusEvent.EventName = updatedEvent.EventName;
            campusEvent.Description = updatedEvent.Description;
            campusEvent.StartTime = updatedEvent.StartTime;
            campusEvent.EndTime = updatedEvent.EndTime;
            campusEvent.IsAllDay = updatedEvent.IsAllDay;

            campusEvent.EventImagePath = updatedEvent.EventImagePath;
            campusEvent.EventImageDisplayName = updatedEvent.EventImageDisplayName;

            campusEvent.Category = updatedEvent.Category;
            campusEvent.Tags = updatedEvent.Tags;

            campusEvent.LocationId = updatedEvent.LocationId;
            campusEvent.RoomNumber = updatedEvent.RoomNumber;

            campusEvent.DepartmentId = updatedEvent.DepartmentId;
            campusEvent.Audience = updatedEvent.Audience;

            campusEvent.ExternalWebsite = updatedEvent.ExternalWebsite;
            campusEvent.EventCost = updatedEvent.EventCost;
            campusEvent.EventStatus = updatedEvent.EventStatus;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = campusEvent.EventId });
        }

        // APPROVED EVENTS
        public async Task<IActionResult> Approved()
        {
            var events = await _context.Events
                .Include(e => e.EventLocation)
                .Include(e => e.EventDepartment)
                .Where(e => e.Status == "Approved" && !e.IsPublished)
                .OrderBy(e => e.StartTime)
                .ToListAsync();

            return View(events);
        }

        // PUBLISHED EVENTS
        public async Task<IActionResult> Published()
        {
            var events = await _context.Events
                .Include(e => e.EventLocation)
                .Include(e => e.EventDepartment)
                .Where(e => e.Status == "Published" && e.IsPublished)
                .OrderBy(e => e.StartTime)
                .ToListAsync();

            return View(events);
        }

        // APPROVE EVENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(string id)
        {
            var campusEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (campusEvent == null)
            {
                return NotFound();
            }

            campusEvent.Status = "Approved";
            campusEvent.ApprovedBy = User.Identity?.Name;
            campusEvent.ApprovedDate = DateTime.Now;
            campusEvent.IsPublished = false;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Approved));
        }

        // REJECT EVENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(string id)
        {
            var campusEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (campusEvent == null)
            {
                return NotFound();
            }

            campusEvent.Status = "Rejected";
            campusEvent.IsPublished = false;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // PUBLISH EVENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(string id)
        {
            var campusEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (campusEvent == null)
            {
                return NotFound();
            }

            if (campusEvent.Status != "Approved")
            {
                return BadRequest();
            }

            campusEvent.Status = "Published";
            campusEvent.IsPublished = true;
            campusEvent.PublishedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Published));
        }
    }
}
