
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
    public class StudentSkillsControllerTests
    {
        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private static StudentSkillsController CreateController(
            AppDbContext context,
            string? studentId = "1")
        {
            var controller = new StudentSkillsController(context);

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

        [Fact]
        public async Task GetMySkills_ReturnsUnauthorized_WhenStudentIdInvalid()
        {
            using var context = CreateContext();

            var controller = CreateController(context, "invalid");

            var result = await controller.GetMySkills();

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task GetMySkills_ReturnsOnlyStudentSkills_OrderedByAverageScore()
        {
            using var context = CreateContext();

            context.StudentSkills.AddRange(
                new StudentSkill
                {
                    StudentId = 1,
                    Topic = "C#",
                    TotalAttempts = 5,
                    AverageScore = 80
                },
                new StudentSkill
                {
                    StudentId = 1,
                    Topic = "Python",
                    TotalAttempts = 3,
                    AverageScore = 95
                },
                new StudentSkill
                {
                    StudentId = 1,
                    Topic = "Java",
                    TotalAttempts = 2,
                    AverageScore = 70
                },
                new StudentSkill
                {
                    StudentId = 2,
                    Topic = "JavaScript",
                    TotalAttempts = 4,
                    AverageScore = 100
                });

            await context.SaveChangesAsync();

            var controller = CreateController(context, "1");

            var result = await controller.GetMySkills();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var skills = Assert.IsAssignableFrom<IEnumerable>(
                okResult.Value).Cast<object>().ToList();

            Assert.Equal(3, skills.Count);

            // Highest average score must appear first.
            Assert.Equal(
                "Python",
                skills[0].GetType()
                    .GetProperty("topic")!
                    .GetValue(skills[0]));

            Assert.Equal(
                "C#",
                skills[1].GetType()
                    .GetProperty("topic")!
                    .GetValue(skills[1]));

            Assert.Equal(
                "Java",
                skills[2].GetType()
                    .GetProperty("topic")!
                    .GetValue(skills[2]));

            // Other student's skill must not appear.
            Assert.DoesNotContain(
                skills,
                s => (string)s.GetType()
                    .GetProperty("topic")!
                    .GetValue(s)! == "JavaScript");
        }

        [Fact]
        public async Task GetMySkills_ReturnsEmptyList_WhenStudentHasNoSkills()
        {
            using var context = CreateContext();

            var controller = CreateController(context, "1");

            var result = await controller.GetMySkills();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var skills = Assert.IsAssignableFrom<IEnumerable>(
                okResult.Value);

            Assert.Empty(skills.Cast<object>());
        }
    }
}
