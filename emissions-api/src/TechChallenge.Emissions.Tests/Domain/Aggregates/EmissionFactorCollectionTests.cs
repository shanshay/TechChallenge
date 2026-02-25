using NUnit.Framework;
using TechChallenge.Emissions.Domain.Aggregates;
using TechChallenge.Emissions.Domain.Entities;

namespace TechChallenge.Emissions.Tests.Aggregates
{
    [TestFixture]
    public class EmissionFactorCollectionTests
    {
        private const long From = 1700000000;
        private const long To = 1700003600;

        [Test]
        public void Constructor_ShouldSetFromAndTo()
        {
            // Act
            var collection = new EmissionFactorCollection(From, To);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(collection.From.Value, Is.EqualTo(From));
                Assert.That(collection.To.Value, Is.EqualTo(To));
                Assert.That(collection.Emissions, Is.Empty);
            });
        }

        [Test]
        public void AddEmission_WithValidEmission_ShouldAddToCollection()
        {
            // Arrange
            var collection = new EmissionFactorCollection(From, To);
            var emission = new Emission
            {
                Timestamp = From + 900,
                KgPerWattHr = 0.3
            };

            // Act
            collection.AddEmission(emission);

            // Assert
            Assert.That(collection.Emissions.Count, Is.EqualTo(1));
            Assert.That(collection.Emissions[0].Timestamp, Is.EqualTo(From + 900));
            Assert.That(collection.Emissions[0].KgPerWattHr, Is.EqualTo(0.3));
        }

        [Test]
        public void AddEmission_WithTimestampLessThanFrom_ShouldThrow()
        {
            // Arrange
            var collection = new EmissionFactorCollection(From, To);
            var emission = new Emission
            {
                Timestamp = From - 100,
                KgPerWattHr = 0.3
            };

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => collection.AddEmission(emission));
            Assert.That(ex.Message, Does.Contain("outside timeframe"));
        }

        [Test]
        public void AddEmission_WithTimestampGreaterThanTo_ShouldThrow()
        {
            // Arrange
            var collection = new EmissionFactorCollection(From, To);
            var emission = new Emission
            {
                Timestamp = To + 100,
                KgPerWattHr = 0.3
            };

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => collection.AddEmission(emission));
            Assert.That(ex.Message, Does.Contain("outside timeframe"));
        }

        [Test]
        public void AddEmission_WithMultipleEmissions_ShouldAddAll()
        {
            // Arrange
            var collection = new EmissionFactorCollection(From, To);

            // Act
            collection.AddEmission(new Emission { Timestamp = From, KgPerWattHr = 0.1 });
            collection.AddEmission(new Emission { Timestamp = From + 900, KgPerWattHr = 0.2 });
            collection.AddEmission(new Emission { Timestamp = From + 1800, KgPerWattHr = 0.3 });

            // Assert
            Assert.That(collection.Emissions.Count, Is.EqualTo(3));
        }
    }
}
