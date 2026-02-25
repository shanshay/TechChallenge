using NUnit.Framework;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Domain.Entities
{
    [TestFixture]
    public class EmissionDataTests
    {
        [Test]
        public void Constructor_ShouldSetProperties()
        {
            // Arrange
            var timestamp = 1700000000L;
            var kgPerWattHour = 0.35;

            // Act
            var emission = new EmissionData(timestamp, kgPerWattHour);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(emission.Timestamp.Value, Is.EqualTo(timestamp));
                Assert.That(emission.KgPerWattHour.Value, Is.EqualTo(kgPerWattHour));
            });
        }
    }
}
