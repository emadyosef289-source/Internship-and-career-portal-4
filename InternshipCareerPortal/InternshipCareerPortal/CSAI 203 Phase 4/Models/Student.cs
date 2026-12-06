using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipCareerPortal.Models
{
    public class Student
    {
        [Key]
        [ForeignKey("User")]
        public int StudentId { get; set; }

        public string Major { get; set; } = "";

        public string Skills { get; set; } = "";

        public int GraduationYear { get; set; }

        public string Summary { get; set; } = "";

        public User User { get; set; } = null!;
    }
}