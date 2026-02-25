using NUnit.Framework;
using TechChallenge.Emissions.Domain.Entities;

namespace TechChallenge.Emissions.Tests.Domain.Entities
{
    [TestFixture]
    public class EmissionTests
    {
        [Test]
        public void Emission_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var timestamp = 1700000000L;
            var kgPerWattHr = 0.35;

            // Act
            var emission = new Emission
            {
                Timestamp = timestamp,
                KgPerWattHr = kgPerWattHr
            };

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(emission.Timestamp, Is.EqualTo(timestamp));
                Assert.That(emission.KgPerWattHr, Is.EqualTo(kgPerWattHr));
            });
        }
    }
}
