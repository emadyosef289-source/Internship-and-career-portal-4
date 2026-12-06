using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using InternshipCareerPortal.Data;
using InternshipCareerPortal.Models;

namespace InternshipCareerPortal.Controllers
{
    [Authorize(Roles = "Recruiter")]
    public class RecruiterController : Controller
    {
        private readonly ApplicationDbContext db;

        public RecruiterController(ApplicationDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public IActionResult CompanyProfile()
        {
            int id = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var recruiter = db.Recruiters.Find(id);

            if (recruiter == null)
                return NotFound();

            var company = db.CompanyProfiles
                .Find(recruiter.CompanyId);

            if (company == null)
                company = new CompanyProfile();

            return View(company);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CompanyProfile(string name,
            string description, string website, string contact)
        {
            int id = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var recruiter = db.Recruiters.Find(id);

            if (recruiter == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(website) ||
                string.IsNullOrWhiteSpace(contact))
            {
                TempData["Message"] = "Please complete all fields";

                return RedirectToAction("CompanyProfile");
            }

            var company = db.CompanyProfiles
                .Find(recruiter.CompanyId);

            if (company == null)
            {
                company = new CompanyProfile();

                db.CompanyProfiles.Add(company);

                recruiter.CompanyProfile = company;
            }

            company.Name = name;
            company.Description = description;
            company.Website = website;
            company.Contact = contact;
            company.VerificationStatus = "Pending";

            db.SaveChanges();

            TempData["Message"] = "Company profile saved successfully";

            return RedirectToAction("CompanyProfile");
        }
    }
}