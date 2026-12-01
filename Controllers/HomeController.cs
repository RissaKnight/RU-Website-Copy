
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RU_ASP_Semester_Project.Data;
using RU_ASP_Semester_Project.ViewModels;
using System.Diagnostics;

namespace RU_ASP_Semester_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // PUBLIC HOME
        public async Task<IActionResult> Index()
        {
            // CHECK IF USER LOGGED IN
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction(
                        "Index", "AdminHome",
                        new { area = "Admin" });
                }

                if (User.IsInRole("Employee"))
                {
                    return RedirectToAction(
                        "Index", "EmployeeHome",
                        new { area = "Employee" });
                }

                if (User.IsInRole("Student"))
                {
                    return RedirectToAction(
                        "Index", "StudentHome",
                        new { area = "Student" });
                }
            }

            // GET PUBLISHED BLOG POSTS
            var blogs = await _context.Blogs
                .Where(b => b.PublishedDate != null)
                .OrderByDescending(b => b.PublishedDate)
                .ToListAsync();

            ViewBag.Blogs = blogs;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // ERROR PAGE
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
