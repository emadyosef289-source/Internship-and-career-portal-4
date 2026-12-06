using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using InternshipCareerPortal.Data;

namespace InternshipCareerPortal.Controllers
{
    [Authorize(Roles = "Student")]
    public class ListingController : Controller
    {
        private readonly ApplicationDbContext db;

        public ListingController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Index(string? search,
            string? skills, string? jobType)
        {
            var listings = db.InternshipListings
                .Include(i => i.CompanyProfile)
                .Where(i => i.Status == "Open" &&
                    i.Deadline >= DateTime.Now &&
                    i.CompanyProfile.VerificationStatus == "Verified");

            if (!string.IsNullOrWhiteSpace(search))
            {
                listings = listings.Where(i =>
                    i.Title.Contains(search) ||
                    i.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(skills))
            {
                listings = listings.Where(i =>
                    i.Skills.Contains(skills));
            }

            if (!string.IsNullOrWhiteSpace(jobType))
            {
                listings = listings.Where(i =>
                    i.JobType == jobType);
            }

            return View(listings.ToList());
        }

        public IActionResult Details(int id)
        {
            var listing = db.InternshipListings
                .Include(i => i.CompanyProfile)
                .FirstOrDefault(i => i.ListingId == id &&
                    i.Status == "Open" &&
                    i.Deadline >= DateTime.Now &&
                    i.CompanyProfile.VerificationStatus == "Verified");

            if (listing == null)
                return NotFound();

            return View(listing);
        }
    }
}