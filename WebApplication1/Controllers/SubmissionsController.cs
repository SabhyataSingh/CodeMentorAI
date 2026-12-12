using Asp.Versioning;
using System.Linq;
using CodeMentorAI.Data;
using CodeMentorAI.DTOs;
using CodeMentorAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CodeMentorAI.Controllers
{
    [ApiVersion("1.0")]
    [Authorize]
    [Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class SubmissionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubmissionsController(AppDbContext context)
        {
            _context = context;
        }

        // Test JWT authentication
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new
            {
                message = "JWT Authentication successful!"
            });
        }

        // Submit student code
        [HttpPost]
        public async Task<IActionResult> SubmitCode(
            [FromBody] SubmissionRequest request)
        {
            // Get student ID from JWT token
            var studentIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(studentIdClaim, out int studentId))
            {
                return Unauthorized(new
                {
                    message = "Invalid student authentication."
                });
            }

            // Verify student exists
            var studentExists = await _context.Students
                .AnyAsync(s => s.StudentId == studentId);

            if (!studentExists)
            {
                return Unauthorized(new
                {
                    message = "Student account not found."
                });
            }

            // Create submission
            var submission = new Submission
            {
                StudentId = studentId,
                Code = request.Code,
                Language = request.Language,
                Topic = request.Topic,
                SubmittedAt = DateTime.UtcNow
            };

            // Save submission
            _context.Submissions.Add(submission);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Code submitted successfully!",
                submissionId = submission.SubmissionId,
                studentId = submission.StudentId,
                language = submission.Language,
                topic = submission.Topic,
                submittedAt = submission.SubmittedAt
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetMySubmissions()
        {
            var studentIdClaim = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

            if (!int.TryParse(studentIdClaim, out int studentId))
            {
                return Unauthorized(new
                {
                    message = "Invalid student authentication."
                });
            }

            var submissions = await _context.Submissions
                .Where(s => s.StudentId == studentId)
                .OrderByDescending(s => s.SubmittedAt)
                .Select(s => new
                {
                    s.SubmissionId,
                    s.Code,
                    s.Language,
                    s.Topic,
                    s.SubmittedAt
                })
                .ToListAsync();

            return Ok(submissions);
        }
    }
}
