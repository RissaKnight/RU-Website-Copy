namespace RU_ASP_Semester_Project.Models
{
    public class PasswordResetSettings
    {
        public string EmailHost { get; set; } = string.Empty;
        public int EmailPort { get; set; } = 587;
        public string EmailUsername { get; set; } = string.Empty;
        public string EmailPassword { get; set; } = string.Empty;
        public string EmailFrom { get; set; } = string.Empty;

        public string TwilioAccountSid { get; set; } = string.Empty;
        public string TwilioAuthToken { get; set; } = string.Empty;
        public string TwilioPhoneNumber { get; set; } = string.Empty;
    }
}