
using CodeMentorAI.Data;
using CodeMentorAI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace CodeMentorAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailVerificationController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public EmailVerificationController(
            AppDbContext context,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _context = context;
            _emailService = emailService;
            _configuration = configuration;
        }

        // VERIFY EMAIL
        [AllowAnonymous]
        [HttpGet("verify")]
        public async Task<IActionResult> Verify(
            [FromQuery] string email,
            [FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(new
                {
                    message = "Invalid verification link."
                });
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == email);

            if (student == null)
            {
                return BadRequest(new
                {
                    message = "Invalid verification link."
                });
            }

            if (student.IsEmailVerified)
            {
                return Ok(new
                {
                    message = "Your email is already verified. You can log in."
                });
            }

            if (string.IsNullOrEmpty(student.EmailVerificationTokenHash) ||
                student.EmailVerificationTokenExpiresAt == null ||
                student.EmailVerificationTokenExpiresAt <= DateTime.UtcNow)
            {
                return BadRequest(new
                {
                    message = "Verification link is invalid or expired."
                });
            }

            var submittedHash =
                PasswordResetTokenHelper.HashToken(token);

            var submittedBytes = Convert.FromHexString(submittedHash);
            var storedBytes = Convert.FromHexString(
                student.EmailVerificationTokenHash);

            if (!CryptographicOperations.FixedTimeEquals(
                submittedBytes, storedBytes))
            {
                return BadRequest(new
                {
                    message = "Verification link is invalid or expired."
                });
            }

            student.IsEmailVerified = true;
            student.EmailVerificationTokenHash = null;
            student.EmailVerificationTokenExpiresAt = null;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Email verified successfully! You can now log in."
            });
        }


        // RESEND VERIFICATION EMAIL
        [AllowAnonymous]
        [HttpPost("resend")]
        public async Task<IActionResult> Resend(
            [FromBody] ResendVerificationRequest request)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == request.Email);

            // Generic response prevents account enumeration
            if (student == null || student.IsEmailVerified)
            {
                return Ok(new
                {
                    message = "If your account requires verification, a new email will be sent."
                });
            }

            var verificationToken =
                PasswordResetTokenHelper.GenerateToken();

            student.EmailVerificationTokenHash =
                PasswordResetTokenHelper.HashToken(verificationToken);

            student.EmailVerificationTokenExpiresAt =
                DateTime.UtcNow.AddMinutes(30);

            await _context.SaveChangesAsync();

            var baseUrl = _configuration["AppSettings:BaseUrl"]
                ?? throw new InvalidOperationException(
                    "AppSettings:BaseUrl is missing.");

            var verificationLink =
                $"{baseUrl.TrimEnd('/')}/verify-email.html" +
                $"?token={Uri.EscapeDataString(verificationToken)}" +
                $"&email={Uri.EscapeDataString(student.Email)}";

            var emailBody = $"""
                <h2>Verify Your CodeMentorAI Email</h2>
                <p>Hello {System.Net.WebUtility.HtmlEncode(student.FullName)},</p>
                <p>Click the link below to verify your email address:</p>
                <p>
                    <a href="{verificationLink}">
                        Verify My Email
                    </a>
                </p>
                <p>This link expires in 30 minutes.</p>
                """;

            try
            {
                await _emailService.SendEmailAsync(
                    student.Email,
                    "Verify Your CodeMentorAI Email",
                    emailBody
                );
            }
            catch (Exception)
            {
                // Do not expose email service details to the client
                return StatusCode(503, new
                {
                    message = "Unable to send verification email. Please try again later."
                });
            }

            return Ok(new
            {
                message = "If your account requires verification, a new email will be sent."
            });
        }
    }

    public class ResendVerificationRequest
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
