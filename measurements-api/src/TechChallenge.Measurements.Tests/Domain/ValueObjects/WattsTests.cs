using TechChallenge.Measurements.Domain.ValueObjects;

namespace TechChallenge.Measurements.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class WattsTests
    {
        [Test]
        public void Constructor_WithValidValue_ShouldCreateInstance()
        {
            // Arrange
            var value = 100.5;

            // Act
            var result = new Watts(value);

            // Assert
            Assert.That(result.Value, Is.EqualTo(value));
        }

        [Test]
        public void Constructor_WithZero_ShouldCreateInstance()
        {
            // Arrange
            var value = 0.0;

            // Act
            var result = new Watts(value);

            // Assert
            Assert.That(result.Value, Is.EqualTo(0.0));
        }

        [Test]
        public void Constructor_WithNegativeValue_ShouldThrowArgumentException()
        {
            // Arrange
            var value = -10.0;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Watts(value));
            Assert.That(ex.Message, Does.Contain("Watts cannot be negative"));
        }
    }
}
