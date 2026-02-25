using NUnit.Framework;
using TechChallenge.Measurements.Domain.Entities;

namespace TechChallenge.Measurements.Tests.Domain.Entities
{
    [TestFixture]
    public class MeasurementTests
    {
        [Test]
        public void Constructor_ShouldCreateMeasurement()
        {
            // Arrange
            var userId = "alpha";
            var timestamp = 1700000000L;
            var watts = 100.5;

            // Act
            var measurement = new Measurement
            {
                UserId = userId,
                Timestamp = timestamp,
                Watts = watts
            };

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(measurement.UserId, Is.EqualTo(userId));
                Assert.That(measurement.Timestamp, Is.EqualTo(timestamp));
                Assert.That(measurement.Watts, Is.EqualTo(watts));
            });
        }
    }
}
