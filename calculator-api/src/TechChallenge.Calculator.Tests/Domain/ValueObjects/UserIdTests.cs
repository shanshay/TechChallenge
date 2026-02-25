using NUnit.Framework;
using TechChallenge.Measurements.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class UserIdTests
    {
        [TestCase("alpha")]
        [TestCase("betta")]
        [TestCase("gamma")]
        [TestCase("delta")]
        public void Constructor_WithValidUserId_ShouldCreateInstance(string userId)
        {
            // Act
            var result = new UserId(userId);

            // Assert
            Assert.That(result.Value, Is.EqualTo(userId.ToLower()));
        }

        [Test]
        public void Constructor_WithInvalidUserId_ShouldThrow()
        {
            // Arrange
            var userId = "invalid_user";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new UserId(userId));
            Assert.That(ex.Message, Does.Contain("not valid"));
        }

        [Test]
        public void EnsureValid_WithValidUserId_ShouldNotThrow()
        {
            // Arrange
            var userId = new UserId("alpha");

            // Act & Assert
            Assert.DoesNotThrow(() => userId.EnsureValid());
        }
    }
}

