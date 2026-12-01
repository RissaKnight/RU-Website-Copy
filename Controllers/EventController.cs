
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Models;
using RU_ASP_Semester_Project.ViewModels;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Controllers
{
    [Authorize]
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // VIEW ALL PUBLISHED EVENTS
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .Include(e => e.EventLocation)
                .Include(e => e.EventDepartment)
                .Where(e => e.IsPublished && e.Status == "Published")
                .OrderBy(e => e.StartTime)
                .ToListAsync();

            return View(events);
        }

        // CREATE EVENT - GET
        public async Task<IActionResult> Create()
        {
            await LoadEventDropdowns();

            var campusEvent = new Event
            {
                EventId = Guid.NewGuid().ToString(),
                LocationId = "",
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1)
            };

            return View("EventForm", campusEvent);
        }

        // CREATE EVENT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event campusEvent)
        {
            var locationExists = await _context.Locations
                .AnyAsync(l => l.LocationId == campusEvent.LocationId);

            if (!locationExists)
            {
                ModelState.AddModelError(
                    nameof(campusEvent.LocationId),
                    "Please select a valid location.");
            }

            if (campusEvent.EndTime < campusEvent.StartTime)
            {
                ModelState.AddModelError(
                    nameof(campusEvent.EndTime),
                    "End time must be after the start time.");
            }

            if (campusEvent.EventCost < 0)
            {
                ModelState.AddModelError(
                    nameof(campusEvent.EventCost),
                    "Event cost cannot be negative.");
            }

            if (ModelState.IsValid)
            {
                campusEvent.EventId = Guid.NewGuid().ToString();
                campusEvent.SubmittedBy = User.Identity?.Name;
                campusEvent.SubmittedDate = DateTime.Now;

                campusEvent.Status = "Pending";
                campusEvent.IsPublished = false;
                campusEvent.EventStatus = "Scheduled";

                campusEvent.ApprovedBy = null;
                campusEvent.ApprovedDate = null;
                campusEvent.PublishedDate = null;

                _context.Events.Add(campusEvent);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadEventDropdowns();

            return View("EventForm", campusEvent);
        }

        // LOAD LOCATION AND DEPARTMENT DROPDOWNS
        private async Task LoadEventDropdowns()
        {
            ViewBag.Locations = new SelectList(
                await _context.Locations
                    .OrderBy(l => l.LocationName)
                    .ToListAsync(),
                "LocationId",
                "LocationName");

            ViewBag.Departments = new SelectList(
                await _context.Departments
                    .OrderBy(d => d.DepartmentName)
                    .ToListAsync(),
                "DepartmentId",
                "DepartmentName");
        }
    }
}
