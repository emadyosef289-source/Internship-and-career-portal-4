namespace InternshipCareerPortal.Models
{
    public class CV
    {
        public int CVId { get; set; }

        public int StudentId { get; set; }

        public string FileName { get; set; } = "";

        public string FilePath { get; set; } = "";

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public Student Student { get; set; } = null!;
    }
}