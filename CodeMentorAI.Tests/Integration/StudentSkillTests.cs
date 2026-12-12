using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CodeMentorAI.Models;
using Xunit;

namespace CodeMentorAI.Tests
{
    public class StudentSkillTests
    {
        // TEST 1: Default Topic
        [Fact]
        public void Topic_ShouldBeEmptyByDefault()
        {
            var skill = new StudentSkill();

            Assert.Equal(string.Empty, skill.Topic);
        }

        // TEST 2: Default attempts
        [Fact]
        public void TotalAttempts_ShouldBeZeroByDefault()
        {
            var skill = new StudentSkill();

            Assert.Equal(0, skill.TotalAttempts);
        }

        // TEST 3: Default AverageScore
        [Fact]
        public void AverageScore_ShouldBeZeroByDefault()
        {
            var skill = new StudentSkill();

            Assert.Equal(0.0, skill.AverageScore);
        }

        // TEST 4: LastPracticedAt should be null
        [Fact]
        public void LastPracticedAt_ShouldBeNullByDefault()
        {
            var skill = new StudentSkill();

            Assert.Null(skill.LastPracticedAt);
        }

        // TEST 5: Student navigation property should be null
        [Fact]
        public void Student_ShouldBeNullByDefault()
        {
            var skill = new StudentSkill();

            Assert.Null(skill.Student);
        }

        // TEST 6: Properties should accept values
        [Fact]
        public void Properties_ShouldAcceptAssignedValues()
        {
            var practicedAt = DateTime.UtcNow;

            var skill = new StudentSkill
            {
                SkillId = 1,
                StudentId = 10,
                Topic = "C#",
                TotalAttempts = 20,
                AverageScore = 85.5,
                LastPracticedAt = practicedAt
            };

            Assert.Equal(1, skill.SkillId);
            Assert.Equal(10, skill.StudentId);
            Assert.Equal("C#", skill.Topic);
            Assert.Equal(20, skill.TotalAttempts);
            Assert.Equal(85.5, skill.AverageScore);
            Assert.Equal(practicedAt, skill.LastPracticedAt);
        }

        // TEST 7: StudentId should accept assigned value
        [Fact]
        public void StudentId_ShouldAcceptAssignedValue()
        {
            var skill = new StudentSkill
            {
                StudentId = 5
            };

            Assert.Equal(5, skill.StudentId);
        }

        // TEST 8: Valid skill should pass validation
        [Fact]
        public void ValidSkill_ShouldPassValidation()
        {
            var skill = new StudentSkill
            {
                StudentId = 1,
                Topic = "Python"
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(skill);

            bool isValid = Validator.TryValidateObject(
                skill, context, results, true);

            Assert.True(isValid);
            Assert.Empty(results);
        }

        // TEST 9: Empty Topic should fail validation
        [Fact]
        public void EmptyTopic_ShouldFailValidation()
        {
            var skill = new StudentSkill
            {
                StudentId = 1,
                Topic = ""
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(skill);

            bool isValid = Validator.TryValidateObject(
                skill, context, results, true);

            Assert.False(isValid);
        }
    }
}