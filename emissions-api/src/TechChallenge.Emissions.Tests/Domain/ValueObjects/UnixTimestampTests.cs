using NUnit.Framework;
using TechChallenge.Emissions.Domain.ValueObjects;

namespace TechChallenge.Emissions.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class UnixTimestampTests
    {
        [Test]
        public void Constructor_WithValidTimestamp_ShouldCreateInstance()
        {
            // Arrange
            var timestamp = 1700000000L;

            // Act
            var result = new UnixTimestamp(timestamp);

            // Assert
            Assert.That(result.Value, Is.EqualTo(timestamp));
        }

        [Test]
        public void Constructor_WithNegativeTimestamp_ShouldThrowArgumentException()
        {
            // Arrange
            var timestamp = -1L;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new UnixTimestamp(timestamp));
            Assert.That(ex.Message, Does.Contain("Timestamp cannot be negative"));
        }

        [Test]
        public void ToDateTimeOffset_ShouldReturnCorrectDateTime()
        {
            // Arrange
            var timestamp = 1700000000L;
            var unixTimestamp = new UnixTimestamp(timestamp);
            var expected = DateTimeOffset.FromUnixTimeSeconds(timestamp);

            // Act
            var result = unixTimestamp.ToDateTimeOffset();

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
