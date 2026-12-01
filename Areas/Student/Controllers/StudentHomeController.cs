using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RU_ASP_Semester_Project.Areas.Student.Models;
using RU_ASP_Semester_Project.Data;

namespace RU_ASP_Semester_Project.Areas.Student.Controllers
{
    [Area("Student")]
    // [Authorize(Roles = "Student")]  // TODO: enable before submission
    public class StudentHomeController : Controller
    {
        public IActionResult Index()
        {
            // TODO: replace sample data with database queries (Enrollment, Grades, Announcements...)
            var model = BuildSampleDashboard();
            return View("~/Areas/Student/Views/Home/Dashboard/Index.cshtml", model);
        }

        private static StudentDashboardViewModel BuildSampleDashboard()
        {
            var today = DayOfWeek.Tuesday; // sample: pretend today is Tuesday

            ScheduleDayViewModel Day(string name, DayOfWeek dow, params ClassBlockViewModel[] classes) =>
                new() { DayName = name, IsToday = dow == today, Classes = classes.ToList() };

            var cs101 = new ClassBlockViewModel { CourseCode = "CS 101", TimeRange = "9:00–10:15", Room = "Science 204", ColorIndex = 1 };
            var math201 = new ClassBlockViewModel { CourseCode = "MATH 201", TimeRange = "10:30–11:45", Room = "Gerry 110", ColorIndex = 2 };
            var eng110 = new ClassBlockViewModel { CourseCode = "ENG 110", TimeRange = "1:00–2:15", Room = "Burpee 302", ColorIndex = 3 };
            var bio105 = new ClassBlockViewModel { CourseCode = "BIO 105", TimeRange = "1:00–2:15", Room = "Science 118", ColorIndex = 4 };
            var psy101 = new ClassBlockViewModel { CourseCode = "PSY 101", TimeRange = "9:00–12:00", Room = "Colman 220", ColorIndex = 5 };

            return new StudentDashboardViewModel
            {
                Sidebar = new StudentSidebarViewModel
                {
                    FullName = "Jane Doe",
                    Initials = "JD",
                    StudentNumber = "R1234567",
                    ProgramName = "B.S. Computer Science",
                    ClassStanding = "Junior",
                    AdvisorName = "Dr. Carter",
                    CurrentTerm = "Fall 2026",
                    UnreadAnnouncements = 3
                },

                FirstName = "Jane",
                TodayLabel = "Tuesday, December 1, 2026 · Week 14 of Fall 2026",

                CumulativeGpa = 3.45m,
                GpaChange = 0.12m,
                CurrentCredits = 17,
                CurrentCourseCount = 5,
                CreditsEarned = 62,
                CreditsRequired = 120,
                NewAnnouncementCount = 3,
                ImportantAnnouncementCount = 1,

                Week = new List<ScheduleDayViewModel>
                {
                    Day("Mon", DayOfWeek.Monday, cs101, eng110),
                    Day("Tue", DayOfWeek.Tuesday, math201, bio105),
                    Day("Wed", DayOfWeek.Wednesday, cs101, eng110),
                    Day("Thu", DayOfWeek.Thursday, math201, bio105),
                    Day("Fri", DayOfWeek.Friday, psy101)
                },

                Announcements = new List<DashboardAnnouncementViewModel>
                {
                    new() { Title = "Spring 2027 registration opens Dec 1", Summary = "Check your registration time in the portal.", Source = "Registrar", PublishedDate = new DateTime(2026, 11, 27), IsImportant = true },
                    new() { Title = "Finals workshop series", Summary = "Study skills sessions every Wednesday.", Source = "Student Success", PublishedDate = new DateTime(2026, 11, 25), IsNew = true },
                    new() { Title = "Campus maintenance notice", Summary = "Science Hall elevator closed Dec 3–5.", Source = "Facilities", PublishedDate = new DateTime(2026, 11, 20) }
                },

                RecentGrades = new List<RecentGradeViewModel>
                {
                    new() { CourseCode = "CS 101", CourseTitle = "Introduction to Programming", LetterGrade = "A" },
                    new() { CourseCode = "MATH 201", CourseTitle = "Calculus II", LetterGrade = "B+" },
                    new() { CourseCode = "ENG 110", CourseTitle = "Academic Writing", LetterGrade = "A-" },
                    new() { CourseCode = "BIO 105", CourseTitle = "Principles of Biology", LetterGrade = null }
                },

                PlanTerms = new List<PlanTermViewModel>
                {
                    new() { TermName = "Fall 2025", Credits = 15, Status = PlanTermStatus.Completed },
                    new() { TermName = "Spring 2026", Credits = 16, Status = PlanTermStatus.Completed },
                    new() { TermName = "Fall 2026", Credits = 17, Status = PlanTermStatus.Current },
                    new() { TermName = "Spring 2027", Credits = 15, Status = PlanTermStatus.Planned },
                    new() { TermName = "Fall 2027", Credits = 16, Status = PlanTermStatus.Planned }
                }
            };
        }
    }
}
