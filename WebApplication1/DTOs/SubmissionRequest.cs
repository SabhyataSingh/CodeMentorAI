
using System.ComponentModel.DataAnnotations;

namespace CodeMentorAI.DTOs
{
    public class SubmissionRequest
    {
        [Required]
        [StringLength(10000, MinimumLength = 1)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Language { get; set; } = "C#";

        [StringLength(80)]
        public string Topic { get; set; } = string.Empty;
    }
}
