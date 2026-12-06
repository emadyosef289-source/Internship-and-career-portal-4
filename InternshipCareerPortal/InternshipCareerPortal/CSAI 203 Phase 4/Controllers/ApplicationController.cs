using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using InternshipCareerPortal.Models;
using InternshipCareerPortal.Data;

namespace InternshipCareerPortal.Controllers
{
    [Authorize(Roles = "Student")]
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext db;

        public ApplicationController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            int studentId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var applications = db.Applications
                .Include(a => a.InternshipListing)
                .Where(a => a.StudentId == studentId)
                .ToList();

            return View(applications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(int listingId, string? coverNote)
        {
            int studentId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var listing = db.InternshipListings
                .Include(i => i.CompanyProfile)
                .FirstOrDefault(i => i.ListingId == listingId);

            if (listing == null ||
                listing.Status != "Open" ||
                listing.Deadline < DateTime.Now ||
                listing.CompanyProfile.VerificationStatus != "Verified")
            {
                TempData["Message"] = "Internship is unavailable";
                return RedirectToAction("Index", "Listing");
            }

            if (db.Applications.Any(a =>
                a.StudentId == studentId &&
                a.ListingId == listingId))
            {
                TempData["Message"] = "You already applied";
                return RedirectToAction("Index");
            }

            var cv = db.CVs
                .Where(c => c.StudentId == studentId)
                .OrderByDescending(c => c.UploadedAt)
                .FirstOrDefault();

            if (cv == null)
            {
                TempData["Message"] = "Upload your CV first";
                return RedirectToAction("CV", "Student");
            }

            Application application = new Application();

            application.StudentId = studentId;
            application.ListingId = listingId;
            application.CVId = cv.CVId;
            application.CoverNote = coverNote ?? "";
            application.Status = "Applied";
            application.AppliedAt = DateTime.Now;

            db.Applications.Add(application);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["Message"] = "Application could not be saved";
                return RedirectToAction("Index");
            }

            TempData["Message"] = "Application submitted successfully";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Withdraw(int id)
        {
            int studentId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var application = db.Applications
                .FirstOrDefault(a =>
                    a.ApplicationId == id &&
                    a.StudentId == studentId);

            if (application == null)
                return NotFound();

            if (application.Status != "Applied")
            {
                TempData["Message"] = "Withdrawal is not allowed";
                return RedirectToAction("Index");
            }

            application.Status = "Withdrawn";

            db.SaveChanges();

            TempData["Message"] = "Application withdrawn successfully";

            return RedirectToAction("Index");
        }
    }
}