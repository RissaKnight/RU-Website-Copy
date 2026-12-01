
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Areas.Employee.Controllers
{
    [Area("Employee")]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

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
    }
}
