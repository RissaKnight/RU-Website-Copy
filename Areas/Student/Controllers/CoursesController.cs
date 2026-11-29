using Microsoft.AspNetCore.Mvc;

namespace RU_ASP_Semester_Project.Areas.Student.Controllers
{
    [Area("Student")]
    public class CoursesController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Areas/Student/Views/Home/Courses/Index.cshtml");
        }
    }
}