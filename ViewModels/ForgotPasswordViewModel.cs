using System.ComponentModel.DataAnnotations;

namespace RU_ASP_Semester_Project.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Please enter your email address or phone number.")]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a delivery method.")]
        public string DeliveryMethod { get; set; } = string.Empty;
    }
}