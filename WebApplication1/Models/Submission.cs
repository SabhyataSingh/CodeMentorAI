
using System.ComponentModel.DataAnnotations;

namespace CodeMentorAI.Models
{
    public class Submission
    {
        [Key]
        public int SubmissionId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Language { get; set; } = "C#";

        public string Topic { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // Student who submitted this code
        public Student? Student { get; set; }
    }
}
