using NUnit.Framework;
using TechChallenge.Calculator.Domain.Aggregates;
using TechChallenge.Calculator.Domain.Entities;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Domain.Aggregates
{
    [TestFixture]
    public class EmissionCalculationTests
    {
        private const string UserId = "alpha";
        private const long From = 1700000000; // 14:00:00
        private const long To = 1700003600;    // 15:00:00

        [Test]
        public void Constructor_WithValidParameters_ShouldCreateInstance()
        {
            // Act
            var calculation = new EmissionCalculation(UserId, From, To);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(calculation.UserId.Value, Is.EqualTo(UserId));
                Assert.That(calculation.From.Value, Is.EqualTo(From));
                Assert.That(calculation.To.Value, Is.EqualTo(To));
            });
        }

        [Test]
        public void Constructor_WithFromGreaterThanTo_ShouldThrow()
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new EmissionCalculation(UserId, To, From));
            Assert.That(ex.Message, Is.EqualTo("From must be less than To"));
        }

        [Test]
        public void AddMeasurement_WithValidMeasurement_ShouldNotThrow()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, To);
            var measurement = new MeasurementData(From + 60, 1000);

            // Act & Assert
            Assert.DoesNotThrow(() => calculation.AddMeasurement(measurement));
        }

        [Test]
        public void AddMeasurement_WithTimestampBeforeFrom_ShouldThrow()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, To);
            var measurement = new MeasurementData(From - 100, 1000);

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => calculation.AddMeasurement(measurement));
            Assert.That(ex.Message, Does.Contain("outside timeframe"));
        }

        [Test]
        public void AddMeasurement_WithTimestampAfterTo_ShouldThrow()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, To);
            var measurement = new MeasurementData(To + 100, 1000);

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => calculation.AddMeasurement(measurement));
            Assert.That(ex.Message, Does.Contain("outside timeframe"));
        }

        [Test]
        public void AddEmissionFactor_WithValidFactor_ShouldNotThrow()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, To);
            var factor = new EmissionData(From + 900, 0.3);

            // Act & Assert
            Assert.DoesNotThrow(() => calculation.AddEmissionFactor(factor));
        }

        [Test]
        public void AddEmissionFactor_WithTimestampBeforeFrom_ShouldThrow()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, To);
            var factor = new EmissionData(From - 100, 0.3);

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => calculation.AddEmissionFactor(factor));
            Assert.That(ex.Message, Does.Contain("outside timeframe"));
        }

        [Test]
        public void CalculateTotalEmissions_WithNoData_ShouldReturnZero()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, To);

            // Act
            var result = calculation.CalculateTotalEmissions();

            // Assert
            Assert.That(result.Value, Is.EqualTo(0));
        }

        [Test]
        public void CalculateTotalEmissions_WithMeasurementsButNoFactors_ShouldReturnZero()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, To);
            calculation.AddMeasurement(new MeasurementData(From + 60, 2000));

            // Act
            var result = calculation.CalculateTotalEmissions();

            // Assert
            Assert.That(result.Value, Is.EqualTo(0));
        }

        [Test]
        public void CalculateTotalEmissions_WithExampleFromReadme_ShouldReturnCorrectValue()
        {
            // Arrange - пример из README
            var calculation = new EmissionCalculation(UserId, From, To);

            // Добавляем измерения (watts) - 14:00-14:15 (интервал 900 секунд)
            calculation.AddMeasurement(new MeasurementData(From + 60, 2000));
            calculation.AddMeasurement(new MeasurementData(From + 120, 2000));
            calculation.AddMeasurement(new MeasurementData(From + 180, 2000));

            // 14:15-14:30
            calculation.AddMeasurement(new MeasurementData(From + 960, 4000));
            calculation.AddMeasurement(new MeasurementData(From + 1020, 4000));

            // 14:30-14:45
            calculation.AddMeasurement(new MeasurementData(From + 1860, 8000));
            calculation.AddMeasurement(new MeasurementData(From + 1920, 8000));

            // 14:45-15:00
            calculation.AddMeasurement(new MeasurementData(From + 2760, 2000));
            calculation.AddMeasurement(new MeasurementData(From + 2820, 2000));

            // Добавляем emission factors
            calculation.AddEmissionFactor(new EmissionData(From, 0.3));      // 14:00-14:15
            calculation.AddEmissionFactor(new EmissionData(From + 900, 0.1)); // 14:15-14:30
            calculation.AddEmissionFactor(new EmissionData(From + 1800, 0.2)); // 14:30-14:45
            calculation.AddEmissionFactor(new EmissionData(From + 2700, 0.2)); // 14:45-15:00

            // Act
            var result = calculation.CalculateTotalEmissions();

            // Assert - ожидаем 0.75 kg как в примере
            Assert.That(result.Value, Is.EqualTo(0.75).Within(0.0001));
        }

        [Test]
        public void CalculateTotalEmissions_WithSingleInterval_ShouldCalculateCorrectly()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, From + 900);

            calculation.AddMeasurement(new MeasurementData(From + 60, 1000));
            calculation.AddEmissionFactor(new EmissionData(From, 0.3));

            // Act
            var result = calculation.CalculateTotalEmissions();

            // Assert: 1000w = 0.25kWh/15min * 0.3 = 0.075 kg
            Assert.That(result.Value, Is.EqualTo(0.075).Within(0.0001));
        }

        [Test]
        public void CalculateTotalEmissions_WithMultipleMeasurementsInInterval_ShouldUseAverage()
        {
            // Arrange
            var calculation = new EmissionCalculation(UserId, From, From + 900);

            calculation.AddMeasurement(new MeasurementData(From + 60, 1000));
            calculation.AddMeasurement(new MeasurementData(From + 120, 2000));
            calculation.AddMeasurement(new MeasurementData(From + 180, 3000));
            calculation.AddEmissionFactor(new EmissionData(From, 0.3));

            // Act
            var result = calculation.CalculateTotalEmissions();

            // Assert: среднее 2000w = 0.5kWh/15min * 0.3 = 0.15 kg
            Assert.That(result.Value, Is.EqualTo(0.15).Within(0.0001));
        }
    }
}
