using System.ComponentModel.DataAnnotations;

namespace InternshipCareerPortal.Models
{
    public class InternshipListing
    {
        [Key]
        public int ListingId { get; set; }

        public int CompanyId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Location { get; set; } = "";

        public string Eligibility { get; set; } = "";

        public string Skills { get; set; } = "";

        public string JobType { get; set; } = "";

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime Deadline { get; set; }

        public string Status { get; set; } = "Open";

        public CompanyProfile CompanyProfile { get; set; } = null!;
    }
}