
using CodeMentorAI.Controllers;
using CodeMentorAI.Data;
using CodeMentorAI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Security.Claims;
using Xunit;

namespace CodeMentorAI.Tests.Controllers
{
    public class AnalyticsControllerTests
    {
        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private static AnalyticsController CreateController(
            AppDbContext context,
            string? studentId = "1")
        {
            var controller = new AnalyticsController(context);

            var claims = new List<Claim>();

            if (studentId != null)
            {
                claims.Add(new Claim(
                    ClaimTypes.NameIdentifier, studentId));
            }

            var identity = new ClaimsIdentity(
                claims, "TestAuthentication");

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            return controller;
        }

        private static object GetProperty(
            object instance, string propertyName)
        {
            return instance.GetType()
                .GetProperty(propertyName)!
                .GetValue(instance)!;
        }

        private static void AddReview(
            AppDbContext context,
            int submissionId,
            int studentId,
            string topic,
            int score,
            DateTime reviewedAt)
        {
            context.Submissions.Add(new Submission
            {
                SubmissionId = submissionId,
                StudentId = studentId,
                Code = "Test code",
                Language = "C#",
                Topic = topic,
                SubmittedAt = reviewedAt
            });

            context.Reviews.Add(new Review
            {
                ReviewId = submissionId,
                SubmissionId = submissionId,
                Score = score,
                ReviewedAt = reviewedAt
            });
        }

        [Fact]
        public async Task GetAnalytics_ReturnsUnauthorized_WhenStudentIdInvalid()
        {
            using var context = CreateContext();

            var controller = CreateController(context, "invalid");

            var result = await controller.GetAnalytics();

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task GetAnalytics_ReturnsZeroStatistics_WhenNoReviewsExist()
        {
            using var context = CreateContext();

            var controller = CreateController(context);

            var result = await controller.GetAnalytics();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var overall = GetProperty(
                okResult.Value!, "overallPerformance");

            Assert.Equal(0, GetProperty(overall, "totalReviews"));
            Assert.Equal(0.0, GetProperty(overall, "averageScore"));
            Assert.Equal(0, GetProperty(overall, "highestScore"));
            Assert.Equal(0, GetProperty(overall, "lowestScore"));

            Assert.Empty((IEnumerable)GetProperty(
                okResult.Value!, "topicPerformance"));

            Assert.Empty((IEnumerable)GetProperty(
                okResult.Value!, "recentPerformance"));
        }

        [Fact]
        public async Task GetAnalytics_ReturnsCorrectOverallStatistics()
        {
            using var context = CreateContext();

            AddReview(context, 1, 1, "C#", 80,
                DateTime.UtcNow.AddDays(-2));

            AddReview(context, 2, 1, "Python", 90,
                DateTime.UtcNow.AddDays(-1));

            AddReview(context, 3, 1, "Java", 70,
                DateTime.UtcNow);

            await context.SaveChangesAsync();

            var controller = CreateController(context);

            var result = await controller.GetAnalytics();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var overall = GetProperty(
                okResult.Value!, "overallPerformance");

            Assert.Equal(3, GetProperty(overall, "totalAttempts"));
            Assert.Equal(3, GetProperty(overall, "totalReviews"));
            Assert.Equal(80.0, GetProperty(overall, "averageScore"));
            Assert.Equal(90, GetProperty(overall, "highestScore"));
            Assert.Equal(70, GetProperty(overall, "lowestScore"));
        }

        [Fact]
        public async Task GetAnalytics_ReturnsTopicWisePerformance()
        {
            using var context = CreateContext();

            AddReview(context, 1, 1, "C#", 80,
                DateTime.UtcNow.AddDays(-2));

            AddReview(context, 2, 1, "C#", 100,
                DateTime.UtcNow.AddDays(-1));

            AddReview(context, 3, 1, "Python", 60,
                DateTime.UtcNow);

            await context.SaveChangesAsync();

            var controller = CreateController(context);

            var result = await controller.GetAnalytics();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var topics = ((IEnumerable)GetProperty(
                okResult.Value!, "topicPerformance"))
                .Cast<object>()
                .ToList();

            Assert.Equal(2, topics.Count);

            // Highest average score should appear first.
            Assert.Equal("C#", GetProperty(topics[0], "topic"));
            Assert.Equal(90.0, GetProperty(topics[0], "averageScore"));
            Assert.Equal(2, GetProperty(topics[0], "totalReviews"));

            Assert.Equal("Python", GetProperty(topics[1], "topic"));
            Assert.Equal(60.0, GetProperty(topics[1], "averageScore"));
        }

        [Fact]
        public async Task GetAnalytics_ReturnsMaximumTenRecentReviews()
        {
            using var context = CreateContext();

            for (int i = 1; i <= 12; i++)
            {
                AddReview(
                    context,
                    i,
                    1,
                    $"Topic {i}",
                    50 + i,
                    DateTime.UtcNow.AddMinutes(i));
            }

            await context.SaveChangesAsync();

            var controller = CreateController(context);

            var result = await controller.GetAnalytics();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var recent = ((IEnumerable)GetProperty(
                okResult.Value!, "recentPerformance"))
                .Cast<object>()
                .ToList();

            Assert.Equal(10, recent.Count);

            Assert.Equal(
                62,
                GetProperty(recent[0], "score"));
        }

        [Fact]
        public async Task GetAnalytics_OnlyIncludesAuthenticatedStudentData()
        {
            using var context = CreateContext();

            AddReview(context, 1, 1, "C#", 80,
                DateTime.UtcNow);

            AddReview(context, 2, 2, "Python", 100,
                DateTime.UtcNow);

            await context.SaveChangesAsync();

            var controller = CreateController(context, "1");

            var result = await controller.GetAnalytics();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var overall = GetProperty(
                okResult.Value!, "overallPerformance");

            Assert.Equal(1, GetProperty(overall, "totalReviews"));
            Assert.Equal(1, GetProperty(overall, "totalAttempts"));
            Assert.Equal(80.0, GetProperty(overall, "averageScore"));
        }
    }
}
