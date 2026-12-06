using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using InternshipCareerPortal.Models;
using InternshipCareerPortal.Data;

namespace InternshipCareerPortal.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext db;

        public AuthController(ApplicationDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Role != "Student" && model.Role != "Recruiter")
            {
                ModelState.AddModelError("", "Invalid role");
                return View(model);
            }

            string email = model.Email.Trim().ToLowerInvariant();

            if (db.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError("", "Email already exists");
                return View(model);
            }

            User user = new User();

            user.Name = model.Name;
            user.Email = email;
            user.Role = model.Role;
            user.AccountStatus = "Active";

            var hasher = new PasswordHasher<User>();

            user.PasswordHash =
                hasher.HashPassword(user, model.Password);

            if (user.Role == "Student")
            {
                Student student = new Student();
                student.User = user;

                db.Students.Add(student);
            }
            else
            {
                Recruiter recruiter = new Recruiter();
                recruiter.User = user;

                db.Recruiters.Add(recruiter);
            }

            db.SaveChanges();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLowerInvariant();

            User? user = db.Users.FirstOrDefault(
                u => u.Email == email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            var hasher = new PasswordHasher<User>();

            var result = hasher.VerifyHashedPassword(
                user, user.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            if (user.AccountStatus != "Active")
            {
                ModelState.AddModelError("", "Account is not active");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    user.UserId.ToString()),

                new Claim(ClaimTypes.Name, user.Name),

                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}