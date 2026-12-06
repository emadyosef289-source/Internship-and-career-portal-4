using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using InternshipCareerPortal.Data;
using InternshipCareerPortal.Models;

namespace InternshipCareerPortal.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext db;

        public StudentController(ApplicationDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public IActionResult Profile()
        {
            int id = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var student = db.Students.Find(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(string major, string skills,
            int graduationYear, string summary)
        {
            int id = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var student = db.Students.Find(id);

            if (student == null)
                return NotFound();

            if (!ModelState.IsValid || graduationYear < 1900 ||
                graduationYear > DateTime.Now.Year + 10)
            {
                ViewBag.Message = "Invalid graduation year";
                return View(student);
            }

            student.Major = major ?? "";
            student.Skills = skills ?? "";
            student.GraduationYear = graduationYear;
            student.Summary = summary ?? "";

            db.SaveChanges();

            ViewBag.Message = "Profile updated successfully";

            return View(student);
        }

        [HttpGet]
        public IActionResult CV()
        {
            int id = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cv = db.CVs
                .Where(c => c.StudentId == id)
                .OrderByDescending(c => c.UploadedAt)
                .FirstOrDefault();

            return View(cv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UploadCV(IFormFile file)
        {
            int id = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (file == null || file.Length == 0)
            {
                TempData["Message"] = "Please select a file";
                return RedirectToAction("CV");
            }

            if (Path.GetExtension(file.FileName).ToLower() != ".pdf"
                || file.Length > 5 * 1024 * 1024)
            {
                TempData["Message"] = "Select a PDF file up to 5 MB";
                return RedirectToAction("CV");
            }

            string folder = Path.Combine(
                Directory.GetCurrentDirectory(), "Uploads");

            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + ".pdf";
            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            CV cv = new CV();

            cv.StudentId = id;
            cv.FileName = Path.GetFileName(file.FileName);
            cv.FilePath = fileName;
            cv.UploadedAt = DateTime.Now;

            db.CVs.Add(cv);
            db.SaveChanges();

            TempData["Message"] = "CV uploaded successfully";

            return RedirectToAction("CV");
        }

        [HttpGet]
        public IActionResult DownloadCV(int id)
        {
            int studentId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cv = db.CVs.FirstOrDefault(c =>
                c.CVId == id && c.StudentId == studentId);

            if (cv == null)
                return NotFound();

            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads", cv.FilePath);

            if (!System.IO.File.Exists(path))
                return NotFound();

            return PhysicalFile(path, "application/pdf", cv.FileName);
        }
    }
}