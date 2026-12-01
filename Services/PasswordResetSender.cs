using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using RU_ASP_Semester_Project.Models;

namespace RU_ASP_Semester_Project.Services
{
    public class PasswordResetSender
    {
        private readonly PasswordResetSettings _settings;
        // CHECK IF EMAIL IS CONFIG
        public bool IsEmailConfigured =>
            !string.IsNullOrWhiteSpace(_settings.EmailHost) &&
            !string.IsNullOrWhiteSpace(_settings.EmailUsername) &&
            !string.IsNullOrWhiteSpace(_settings.EmailPassword) &&
            !string.IsNullOrWhiteSpace(_settings.EmailFrom);

        // CHECK IF TWILIO IS CONFIG
        public bool IsTwilioConfigured =>
            !string.IsNullOrWhiteSpace(_settings.TwilioAccountSid) &&
            !string.IsNullOrWhiteSpace(_settings.TwilioAuthToken) &&
            !string.IsNullOrWhiteSpace(_settings.TwilioPhoneNumber);

        public PasswordResetSender(
            IOptions<PasswordResetSettings> settings)
        {
            _settings = settings.Value;
        }

        // SEND PASSWORD RESET LINK BY EMAIL
        public async Task SendEmailAsync(string email, string resetLink)
        {
            if (string.IsNullOrWhiteSpace(_settings.EmailHost) ||
                string.IsNullOrWhiteSpace(_settings.EmailUsername) ||
                string.IsNullOrWhiteSpace(_settings.EmailPassword) ||
                string.IsNullOrWhiteSpace(_settings.EmailFrom))
            {
                throw new InvalidOperationException(
                    "Email settings have not been configured.");
            }

            using var message = new MailMessage();

            message.From = new MailAddress(_settings.EmailFrom);
            message.To.Add(email);
            message.Subject = "Password Reset - Rockford University";

            message.Body = $@"
                <h2>Password Reset Request</h2>
                <p>You requested to reset your Rockford University password.</p>
                <p>Click the link below to create a new password:</p>
                <p><a href=""{resetLink}"">Reset My Password</a></p>
                <p>If you did not request this, you can ignore this email.</p>
                <p>This link will expire automatically.</p>";

            message.IsBodyHtml = true;

            using var smtp = new SmtpClient(
                _settings.EmailHost,
                _settings.EmailPort);

            smtp.Credentials = new NetworkCredential(
                _settings.EmailUsername,
                _settings.EmailPassword);

            smtp.EnableSsl = true;

            await smtp.SendMailAsync(message);
        }

        // SEND PASSWORD RESET LINK BY TEXT MESSAGE
        public async Task SendSmsAsync(string phoneNumber, string resetLink)
        {
            if (string.IsNullOrWhiteSpace(_settings.TwilioAccountSid) ||
                string.IsNullOrWhiteSpace(_settings.TwilioAuthToken) ||
                string.IsNullOrWhiteSpace(_settings.TwilioPhoneNumber))
            {
                throw new InvalidOperationException(
                    "Twilio settings have not been configured.");
            }

            TwilioClient.Init(
                _settings.TwilioAccountSid,
                _settings.TwilioAuthToken);

            await MessageResource.CreateAsync(
                to: new PhoneNumber(phoneNumber),
                from: new PhoneNumber(_settings.TwilioPhoneNumber),
                body: $"Rockford University password reset: {resetLink}");
        }
    }
}