using System.ComponentModel.DataAnnotations;
namespace InternshipCareerPortal.Models
{
    public class CompanyProfile
    {
        [Key]
        public int CompanyId { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string Website { get; set; } = "";

        public string Contact { get; set; } = "";

        public string VerificationStatus { get; set; } = "Pending";
    }
}