using NUnit.Framework;
using TechChallenge.Calculator.Domain.Entities;

namespace TechChallenge.Calculator.Tests.Domain.Entities
{
    [TestFixture]
    public class MeasurementDataTests
    {
        [Test]
        public void Constructor_ShouldSetProperties()
        {
            // Arrange
            var timestamp = 1700000000L;
            var watts = 1000.0;

            // Act
            var measurement = new MeasurementData(timestamp, watts);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(measurement.Timestamp.Value, Is.EqualTo(timestamp));
                Assert.That(measurement.Watts.Value, Is.EqualTo(watts));
            });
        }
    }
}
