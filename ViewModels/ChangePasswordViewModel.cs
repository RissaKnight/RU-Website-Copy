using System.ComponentModel.DataAnnotations;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class ChangePasswordViewModel
    {
        // CURRENT PASSWORD
        [Required(ErrorMessage = "Please enter your current password.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        // NEW PASSWORD
        [Required(ErrorMessage = "Please enter your new password.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        // CONFIRM NEW PASSWORD
        [Required(ErrorMessage = "Please confirm your new password.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}