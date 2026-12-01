
using System.ComponentModel.DataAnnotations;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class AdminCreateUsersViewModel
    {
        // BASIC USER INFORMATION
        [Required]
        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        // ACCOUNT INFORMATION
        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // USER TYPE
        [Required]
        public string UserType { get; set; } = string.Empty;

        // SHARED PERSONAL INFORMATION
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        // STUDENT INFORMATION
        public int? ProgramId { get; set; }

        // EMPLOYEE INFORMATION
        public string? JobTitle { get; set; }

        public int? DepartmentId { get; set; }

        // ADMIN INFORMATION
        public string? AdminDepartmentId { get; set; }
    }
}
