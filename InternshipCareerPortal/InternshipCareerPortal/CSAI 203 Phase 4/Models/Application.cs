using System.ComponentModel.DataAnnotations;

namespace InternshipCareerPortal.Models
{
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        public int StudentId { get; set; }

        public int ListingId { get; set; }

        public int CVId { get; set; }

        public DateTime AppliedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Applied";

        public string CoverNote { get; set; } = "";

        public Student Student { get; set; } = null!;

        public InternshipListing InternshipListing { get; set; } = null!;

        public CV CV { get; set; } = null!;
    }
}