using TechChallenge.Measurements.Domain.ValueObjects;

namespace TechChallenge.Measurements.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class UserIdTests
    {
        [Test]
        public void Constructor_WithValidUserId_ShouldCreateInstance()
        {
            // Arrange
            var userId = "alpha";

            // Act
            var result = new UserId(userId);

            // Assert
            Assert.That(result.Value, Is.EqualTo(userId));
        }

        [Test]
        public void Constructor_WithValidUserIdInUpperCase_ShouldConvertToLower()
        {
            // Arrange
            var userId = "ALPHA";

            // Act
            var result = new UserId(userId);

            // Assert
            Assert.That(result.Value, Is.EqualTo("alpha"));
        }

        [Test]
        public void Constructor_WithInvalidUserId_ShouldThrowArgumentException()
        {
            // Arrange
            var userId = "invalid_user";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new UserId(userId));
            Assert.That(ex.Message, Does.Contain("not valid"));
        }

        [Test]
        public void Constructor_WithEmptyUserId_ShouldThrowArgumentException()
        {
            // Arrange
            var userId = "";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new UserId(userId));
            Assert.That(ex.Message, Does.Contain("cannot be empty"));
        }

        [TestCase("alpha")]
        [TestCase("beta")]
        [TestCase("gamma")]
        [TestCase("delta")]
        public void EnsureValid_WithValidUserId_ShouldNotThrow(string userId)
        {
            // Arrange
            var user = new UserId(userId);

            // Act & Assert
            Assert.DoesNotThrow(() => user.EnsureValid());
        }
    }
}
