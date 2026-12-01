
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class NewsManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NewsManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // VIEW PENDING NEWS
        public async Task<IActionResult> Index()
        {
            var news = await _context.News
                .Where(n => n.Status == "Pending")
                .OrderByDescending(n => n.SubmittedDate)
                .ToListAsync();

            return View(news);
        }

        // VIEW APPROVED NEWS
        public async Task<IActionResult> Approved()
        {
            var news = await _context.News
                .Where(n => n.Status == "Approved" && !n.IsPublished)
                .OrderByDescending(n => n.ApprovedDate)
                .ToListAsync();

            return View(news);
        }

        // VIEW PUBLISHED NEWS
        public async Task<IActionResult> Published()
        {
            var news = await _context.News
                .Where(n => n.IsPublished && n.Status == "Approved")
                .OrderByDescending(n => n.PublishedDate)
                .ToListAsync();

            return View(news);
        }

        // VIEW NEWS DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var news = await _context.News
                .FirstOrDefaultAsync(n => n.NewsId == id);

            if (news == null)
            {
                return NotFound();
            }

            return View(news);
        }

        // APPROVE NEWS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var news = await _context.News.FindAsync(id);

            if (news == null || news.Status != "Pending")
            {
                return NotFound();
            }

            news.Status = "Approved";
            news.ApprovedBy = User.Identity?.Name;
            news.ApprovedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = id });
        }

        // REJECT NEWS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var news = await _context.News.FindAsync(id);

            if (news == null || news.Status != "Pending")
            {
                return NotFound();
            }

            news.Status = "Rejected";
            news.IsPublished = false;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = id });
        }

        // PUBLISH APPROVED NEWS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(int id)
        {
            var news = await _context.News.FindAsync(id);

            if (news == null ||
                news.Status != "Approved" ||
                news.IsPublished)
            {
                return NotFound();
            }

            news.IsPublished = true;
            news.PublishedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = id });
        }

        // DISPLAY EDIT NEWS FORM
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var news = await _context.News.FindAsync(id);

            if (news == null)
            {
                return NotFound();
            }

            return View(news);
        }

        // SAVE EDITED NEWS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, News news)
        {
            if (id != news.NewsId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(news);
            }

            var existingNews = await _context.News.FindAsync(id);

            if (existingNews == null)
            {
                return NotFound();
            }

            existingNews.Title = news.Title;
            existingNews.Author = news.Author;
            existingNews.Content = news.Content;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = id });
        }
    }
}
