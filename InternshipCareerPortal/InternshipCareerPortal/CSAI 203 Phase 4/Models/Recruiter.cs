using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipCareerPortal.Models
{
    public class Recruiter
    {
        [Key]
        [ForeignKey("User")]
        public int RecruiterId { get; set; }

        public int? CompanyId { get; set; }

        public User User { get; set; } = null!;

        public CompanyProfile? CompanyProfile { get; set; }
    }
}