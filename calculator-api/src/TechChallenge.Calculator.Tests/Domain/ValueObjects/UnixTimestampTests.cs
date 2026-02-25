using NUnit.Framework;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Domain.ValueObjects
{
    [TestFixture]
    public class UnixTimestampTests
    {
        [Test]
        public void Constructor_WithValidTimestamp_ShouldCreateInstance()
        {
            // Arrange
            var value = 1700000000L;

            // Act
            var result = new UnixTimestamp(value);

            // Assert
            Assert.That(result.Value, Is.EqualTo(value));
        }

        [Test]
        public void RoundToNearest15Minutes_ShouldRoundDownToNearest15Minutes()
        {
            // Arrange
            var timestamp = new UnixTimestamp(1700000123L); // 14:00:23

            // Act
            var result = timestamp.RoundToNearest15Minutes();

            // Assert
            Assert.That(result.Value, Is.EqualTo(1700000000L)); // 14:00:00
        }

        [Test]
        public void RoundToNearest15Minutes_ShouldNotChange_WhenExactly15Minutes()
        {
            // Arrange
            var timestamp = new UnixTimestamp(1700000900L); // 14:15:00

            // Act
            var result = timestamp.RoundToNearest15Minutes();

            // Assert
            Assert.That(result.Value, Is.EqualTo(1700000900L));
        }

        [Test]
        public void ComparisonOperators_ShouldWorkCorrectly()
        {
            // Arrange
            var t1 = new UnixTimestamp(100);
            var t2 = new UnixTimestamp(200);

            // Assert
            Assert.That(t1 < t2, Is.True);
            Assert.That(t1 > t2, Is.False);
            Assert.That(t1 <= t2, Is.True);
            Assert.That(t1 >= t2, Is.False);
        }
    }
}
