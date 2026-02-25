using NUnit.Framework;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class WattsTests
    {
        [Test]
        public void Constructor_WithValidValue_ShouldCreateInstance()
        {
            // Arrange
            var value = 1000.0;

            // Act
            var result = new Watts(value);

            // Assert
            Assert.That(result.Value, Is.EqualTo(value));
        }

        [Test]
        public void Constructor_WithNegativeValue_ShouldThrow()
        {
            // Arrange
            var value = -100.0;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Watts(value));
            Assert.That(ex.Message, Does.Contain("Watts cannot be negative"));
        }

        [TestCase(1000, 0.25)]
        [TestCase(2000, 0.5)]
        [TestCase(500, 0.125)]
        [TestCase(0, 0)]
        public void ToKilowattHourFor15Minutes_ShouldCalculateCorrectly(double wattsValue, double expectedKwh)
        {
            // Arrange
            var watts = new Watts(wattsValue);

            // Act
            var result = watts.ToKilowattHourFor15Minutes();

            // Assert
            Assert.That(result.Value, Is.EqualTo(expectedKwh).Within(0.0001));
        }
    }
}
