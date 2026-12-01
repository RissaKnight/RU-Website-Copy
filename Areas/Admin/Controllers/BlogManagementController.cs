using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BlogManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BlogManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // DISPLAY ALL BLOG POSTS
        public async Task<IActionResult> Index()
        {
            var blogs = await _context.Blogs
                .OrderByDescending(b => b.PublishedDate)
                .ToListAsync();

            return View(blogs);
        }
        // DISPLAY CREATE BLOG FORM
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // SAVE NEW BLOG POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Blog blog)
        {
            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // DISPLAY EDIT BLOG FORM
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var blog = await _context.Blogs.FindAsync(id);

            if (blog == null)
            {
                return NotFound();
            }

            return View(blog);
        }

        // SAVE EDITED BLOG POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Blog blog)
        {
            if (id != blog.BlogId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(blog);
            }

            _context.Blogs.Update(blog);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE BLOG POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var blog = await _context.Blogs.FindAsync(id);

            if (blog == null)
            {
                return NotFound();
            }

            _context.Blogs.Remove(blog);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}