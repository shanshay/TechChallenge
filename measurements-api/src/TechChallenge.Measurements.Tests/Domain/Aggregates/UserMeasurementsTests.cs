using TechChallenge.Measurements.Domain.Aggregates;
using TechChallenge.Measurements.Domain.Entities;

namespace TechChallenge.Measurements.Tests.Domain.Aggregates
{
    public class UserMeasurementsTests
    {
        private const string UserId = "alpha";
        private const long From = 1700000000;
        private const long To = 1700003600;
        
        [Test]
        public void Constructor_WithValidParameters_ShouldCreateInstance()
        {
            // Act
            var result = new UserMeasurements(UserId, From, To);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.UserId.Value, Is.EqualTo(UserId));
                Assert.That(result.From, Is.EqualTo(From));  // long, не Value
                Assert.That(result.To, Is.EqualTo(To));      // long, не Value
            });
        }

        [Test]
        public void Constructor_WithInvalidUserId_ShouldThrow()
        {
            // Arrange
            var invalidUserId = "invalid";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new UserMeasurements(invalidUserId, From, To));
            Assert.That(ex.Message, Does.Contain("not valid"));
        }

        [Test]
        public void AddMeasurement_WithValidMeasurement_ShouldAddToList()
        {
            // Arrange
            var aggregate = new UserMeasurements(UserId, From, To);
            var measurement = new Measurement
            {
                UserId = UserId,
                Timestamp = From + 60,
                Watts = 1000
            };

            // Act
            aggregate.AddMeasurement(measurement);

            // Assert
            Assert.That(aggregate.Measurements.Count, Is.EqualTo(1));
            Assert.That(aggregate.Measurements[0], Is.EqualTo(measurement));
        }

        [Test]
        public void AddMeasurement_WithWrongUserId_ShouldThrow()
        {
            // Arrange
            var aggregate = new UserMeasurements(UserId, From, To);
            var measurement = new Measurement
            {
                UserId = "betta",
                Timestamp = From + 60,
                Watts = 1000
            };

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => aggregate.AddMeasurement(measurement));
            Assert.That(ex.Message, Does.Contain("belongs to user"));
        }

        [Test]
        public void AddMeasurement_WithTimestampBeforeFrom_ShouldThrow()
        {
            // Arrange
            var aggregate = new UserMeasurements(UserId, From, To);
            var measurement = new Measurement
            {
                UserId = UserId,
                Timestamp = From - 100,
                Watts = 1000
            };

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => aggregate.AddMeasurement(measurement));
            Assert.That(ex.Message, Does.Contain("outside timeframe"));
        }

        [Test]
        public void AddMeasurement_WithTimestampAfterTo_ShouldThrow()
        {
            // Arrange
            var aggregate = new UserMeasurements(UserId, From, To);
            var measurement = new Measurement
            {
                UserId = UserId,
                Timestamp = To + 100,
                Watts = 1000
            };

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => aggregate.AddMeasurement(measurement));
            Assert.That(ex.Message, Does.Contain("outside timeframe"));
        }
    }
}
