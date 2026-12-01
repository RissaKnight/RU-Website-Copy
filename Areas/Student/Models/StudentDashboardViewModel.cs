namespace RU_ASP_Semester_Project.Areas.Student.Models
{
    // Everything the Student Dashboard page needs.
    // The controller fills this in (sample data for now, database later),
    // so the view never has to change when we switch to real data.
    public class StudentDashboardViewModel
    {
        public StudentSidebarViewModel Sidebar { get; set; } = new();

        public string FirstName { get; set; } = string.Empty;
        public string TodayLabel { get; set; } = string.Empty;      // e.g. "Tuesday, December 1, 2026 · Week 14 of Fall 2026"

        // KPI cards
        public decimal CumulativeGpa { get; set; }
        public decimal? GpaChange { get; set; }                      // vs. last term, null if first term
        public int CurrentCredits { get; set; }
        public int CurrentCourseCount { get; set; }
        public int CreditsEarned { get; set; }
        public int CreditsRequired { get; set; }
        public int NewAnnouncementCount { get; set; }
        public int ImportantAnnouncementCount { get; set; }

        public int DegreeProgressPercent =>
            CreditsRequired == 0 ? 0 : (int)Math.Round(CreditsEarned * 100.0 / CreditsRequired);

        public List<ScheduleDayViewModel> Week { get; set; } = new();
        public List<DashboardAnnouncementViewModel> Announcements { get; set; } = new();
        public List<RecentGradeViewModel> RecentGrades { get; set; } = new();
        public List<PlanTermViewModel> PlanTerms { get; set; } = new();
    }

    // Shared by every Student page that shows the left sidebar.
    public class StudentSidebarViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public string ClassStanding { get; set; } = string.Empty;   // Freshman, Sophomore, Junior, Senior
        public string AdvisorName { get; set; } = string.Empty;
        public string CurrentTerm { get; set; } = string.Empty;
        public int UnreadAnnouncements { get; set; }
    }

    public class ScheduleDayViewModel
    {
        public string DayName { get; set; } = string.Empty;         // Mon, Tue, ...
        public bool IsToday { get; set; }
        public List<ClassBlockViewModel> Classes { get; set; } = new();
    }

    public class ClassBlockViewModel
    {
        public string CourseCode { get; set; } = string.Empty;
        public string TimeRange { get; set; } = string.Empty;       // "9:00–10:15"
        public string Room { get; set; } = string.Empty;
        public int ColorIndex { get; set; }                         // 1-5, same course = same color
    }

    public class DashboardAnnouncementViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;          // who posted it
        public DateTime PublishedDate { get; set; }
        public bool IsImportant { get; set; }
        public bool IsNew { get; set; }
    }

    public class RecentGradeViewModel
    {
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public string? LetterGrade { get; set; }                    // null = in progress
    }

    public enum PlanTermStatus { Completed, Current, Planned }

    public class PlanTermViewModel
    {
        public string TermName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public PlanTermStatus Status { get; set; }
    }
}
