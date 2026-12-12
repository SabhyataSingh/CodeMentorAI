
using System.ComponentModel.DataAnnotations;

namespace CodeMentorAI.DTOs
{
    public class UpdateStudentProfileRequest
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
