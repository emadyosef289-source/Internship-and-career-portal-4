using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipCareerPortal.Models
{
    public class Administrator
    {
        [Key]
        [ForeignKey("User")]
        public int AdminId { get; set; }

        public User User { get; set; } = null!;
    }
}