using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using RU_ASP_Semester_Project.Data;
using System.Threading.Tasks;
using System.Diagnostics;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Security.Claims;
using RU_ASP_Semester_Project.ViewModels;
using RU_ASP_Semester_Project.Services;

namespace RU_ASP_Semester_Project.Controllers 
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly PasswordResetSender _passwordResetSender;

        private readonly ApplicationDbContext _context;
        //connect login manage and database
        public AccountController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context,
            PasswordResetSender passwordResetSender)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
            _passwordResetSender = passwordResetSender;
        }

        public IActionResult Login()
        {
            return View();
        }
        // POST /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            //check if valid
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            //check user and pass
            var result = await _signInManager.PasswordSignInAsync(
                model.Username,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);
            if (result.Succeeded)
            {
                // get logged in user info
                var user = await _signInManager.UserManager.FindByNameAsync(model.Username);
                //check if user found
                if (user == null)
                {
                    ModelState.AddModelError("", "Unable to find user information.");
                    return View(model);
                }

                //ADMIN
                //check if user is admin
                if (await _signInManager.UserManager.IsInRoleAsync(user, "Admin"))
                {
                    //retrieve admin info from database by id
                    var admin = await _context.Admins
                        .FirstOrDefaultAsync(a => a.AdminId == user.Id);
                    //check if admin info found
                    if (admin == null)
                    {
                        ModelState.AddModelError("", "Unable to find admin information.");
                        return View(model);
                    }
                    //store admin info in session
                    var claims = new List<Claim>
                    {
                        new Claim("FirstName", admin.FirstName),
                        new Claim("LastName", admin.LastName ?? "")
                    };
                    //update the login cookie with the user name claims
                    await _signInManager.SignInWithClaimsAsync(user, model.RememberMe, claims);

                    //return to admin dash
                    return RedirectToAction("Index", "AdminHome",
                        new { area = "Admin" });

                }
                //EMPLOYEE
                //check user is employee
                if (await _signInManager.UserManager.IsInRoleAsync(user, "Employee"))
                {
                    //retrieve employee info from database by id
                    var employee = await _context.Employees
                        .FirstOrDefaultAsync(e => e.EmployeeId == user.Id);

                    //check if employee info found
                    if (employee == null)
                    {
                        ModelState.AddModelError("", "Unable to find employee information.");
                        return View(model);
                    }
                    //store admin info in session
                    var claims = new List<Claim>
                    {
                        new Claim("FirstName", employee.FirstName),
                        new Claim("LastName", employee.LastName ?? "")
                    };
                    //update the login cookie with the user name claims
                    await _signInManager.SignInWithClaimsAsync(user, model.RememberMe, claims);


                    //return to employee dash
                    return RedirectToAction("Index", "EmployeeHome",
                        new { area = "Employee" });
                }
                //STUDENT
                //check if user is student
                if (await _signInManager.UserManager.IsInRoleAsync(user, "Student"))
                {
                    //retreive student info from database by id
                    var student = await _context.Students
                        .FirstOrDefaultAsync(s => s.StudentId == user.Id);

                    //check if student info found
                    if (student == null)
                    {
                        ModelState.AddModelError("", "Unable to find student information.");
                        return View(model);
                    }
                    //store admin info in session
                    var claims = new List<Claim>
                    {
                        new Claim("FirstName", student.FirstName),
                        new Claim("LastName", student.LastName ?? "")
                    };
                    //update the login cookie with the user name claims
                    await _signInManager.SignInWithClaimsAsync(user, model.RememberMe, claims);


                    //return to student dash
                    return RedirectToAction("Index", "StudentHome",
                        new { area = "Student" });
                }

                // check if no match role found
                ModelState.AddModelError("", "User doesn't have an assigned role.");
                await _signInManager.SignOutAsync();
                return View(model);

            }
            else
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }
        }

        // DISPLAY FORGOT PASSWORD PAGE
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // PROCESS FORGOT PASSWORD REQUEST
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // FIND USER BY EMAIL OR PHONE
            IdentityUser? user = null;

            if (model.DeliveryMethod == "Email")
            {
                user = await _userManager.FindByEmailAsync(model.EmailOrPhone);
            }
            else if (model.DeliveryMethod == "SMS")
            {
                user = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == model.EmailOrPhone);
            }
            else
            {
                ModelState.AddModelError("", "Please select Email or Text Message.");
                return View(model);
            }

            // SHOW THE SAME MESSAGE WHETHER OR NOT THE ACCOUNT EXISTS
            if (user == null || string.IsNullOrWhiteSpace(user.Email))
            {
                TempData["SuccessMessage"] =
                    "If an account matches the information provided, a reset link has been sent.";

                return RedirectToAction(nameof(ForgotPassword));
            }

            // GENERATE PASSWORD RESET TOKEN
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));

            // CREATE RESET LINK
            var resetLink = Url.Action(
                "ResetPassword",
                "Account",
                new { email = user.Email, token = encodedToken },
                Request.Scheme);

            if (string.IsNullOrEmpty(resetLink))
            {
                ModelState.AddModelError("", "Unable to create the password reset link.");
                return View(model);
            }

            try
            {
                // SEND OR SIMULATE EMAIL RECOVERY
                if (model.DeliveryMethod == "Email")
                {
                    if (_passwordResetSender.IsEmailConfigured)
                    {
                        await _passwordResetSender.SendEmailAsync(
                            user.Email,
                            resetLink);

                        TempData["SuccessMessage"] =
                            "A password recovery email has been sent.";
                    }
                    else
                    {
                        TempData["RecoveryLink"] = resetLink;
                        TempData["RecoveryMethod"] = "Email";

                        TempData["SuccessMessage"] =
                            "Email recovery has been simulated.";
                    }
                }

                // SEND OR SIMULATE TEXT MESSAGE RECOVERY
                else
                {
                    if (_passwordResetSender.IsTwilioConfigured)
                    {
                        await _passwordResetSender.SendSmsAsync(
                            user.PhoneNumber!,
                            resetLink);

                        TempData["SuccessMessage"] =
                            "A password recovery text message has been sent.";
                    }
                    else
                    {
                        TempData["RecoveryLink"] = resetLink;
                        TempData["RecoveryMethod"] = "Text Message";

                        TempData["SuccessMessage"] =
                            "Text message recovery has been simulated.";
                    }
                }
            }
            catch
            {
                ModelState.AddModelError(
                    "",
                    "We couldn't send the recovery message. Please try again later.");

                return View(model);
            }

            TempData["SuccessMessage"] =
                "If an account matches the information provided, a reset link has been sent.";

            return RedirectToAction(nameof(ForgotPassword));
        }

        // DISPLAY RESET PASSWORD PAGE
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        // SAVE NEW PASSWORD
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Unable to reset this password.");
                return View(model);
            }

            string decodedToken;

            try
            {
                decodedToken = Encoding.UTF8.GetString(
                    WebEncoders.Base64UrlDecode(model.Token));
            }
            catch (FormatException)
            {
                ModelState.AddModelError("", "The password reset link is invalid.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                decodedToken,
                model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] =
                    "Your password has been changed successfully.";

                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // DISPLAY CHANGE PASSWORD PAGE
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // CHANGE USER PASSWORD
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // GET CURRENT LOGGED-IN USER
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            // CHANGE PASSWORD
            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);

                TempData["SuccessMessage"] = "Your password has been changed successfully.";

                return RedirectToAction("ChangePassword");
            }

            // DISPLAY PASSWORD ERRORS
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // POST /Account/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            //if logout take to main public home page
            return RedirectToAction("Index", "Home");

            //return Content("LOGOUT METHOD WAS REACHED");
        }

    }
}
