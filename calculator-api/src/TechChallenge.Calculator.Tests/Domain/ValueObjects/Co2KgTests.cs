using NUnit.Framework;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class Co2KgTests
    {
        [Test]
        public void Constructor_WithValidValue_ShouldCreateInstance()
        {
            // Arrange
            var value = 0.75;

            // Act
            var result = new Co2Kg(value);

            // Assert
            Assert.That(result.Value, Is.EqualTo(value));
        }

        [Test]
        public void Constructor_WithNegativeValue_ShouldThrow()
        {
            // Arrange
            var value = -0.1;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Co2Kg(value));
            Assert.That(ex.Message, Does.Contain("CO2 cannot be negative"));
        }

        [Test]
        public void Zero_ShouldReturnZero()
        {
            // Act
            var result = Co2Kg.Zero;

            // Assert
            Assert.That(result.Value, Is.EqualTo(0));
        }

        [Test]
        public void OperatorAdd_ShouldSumValues()
        {
            // Arrange
            var co2_1 = new Co2Kg(0.5);
            var co2_2 = new Co2Kg(0.3);

            // Act
            var result = co2_1 + co2_2;

            // Assert
            Assert.That(result.Value, Is.EqualTo(0.8));
        }

        [Test]
        public void ToRoundedValue_ShouldRoundToSpecifiedDecimals()
        {
            // Arrange
            var co2 = new Co2Kg(0.123456789);

            // Act
            var rounded = co2.ToRoundedValue(4);

            // Assert
            Assert.That(rounded, Is.EqualTo(0.1235));
        }
    }
}
