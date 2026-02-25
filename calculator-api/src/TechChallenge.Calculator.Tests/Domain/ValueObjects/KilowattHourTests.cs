using NUnit.Framework;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class KilowattHourTests
    {
        [Test]
        public void Constructor_WithValidValue_ShouldCreateInstance()
        {
            // Arrange
            var value = 2.5;

            // Act
            var result = new KilowattHour(value);

            // Assert
            Assert.That(result.Value, Is.EqualTo(value));
        }

        [Test]
        public void MultiplyBy_WithEmissionFactor_ShouldReturnCo2Kg()
        {
            // Arrange
            var kwh = new KilowattHour(2.5);
            var factor = new KgPerWattHour(0.3);

            // Act
            var result = kwh.MultiplyBy(factor);

            // Assert
            Assert.That(result.Value, Is.EqualTo(0.75));
        }

        [TestCase(1.0, 0.5, 0.5)]
        [TestCase(2.0, 0.25, 0.5)]
        [TestCase(10.0, 0.1, 1.0)]
        public void MultiplyBy_WithVariousInputs_ShouldCalculateCorrectly(double kwhValue, double factorValue, double expected)
        {
            // Arrange
            var kwh = new KilowattHour(kwhValue);
            var factor = new KgPerWattHour(factorValue);

            // Act
            var result = kwh.MultiplyBy(factor);

            // Assert
            Assert.That(result.Value, Is.EqualTo(expected).Within(0.0001));
        }
    }
}
