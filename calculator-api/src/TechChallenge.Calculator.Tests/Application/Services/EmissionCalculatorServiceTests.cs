using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using TechChallenge.Calculator.Application.Services;
using TechChallenge.Calculator.Domain.Entities;
using TechChallenge.Calculator.Domain.Interfaces;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Tests.Application.Services
{
    [TestFixture]
    public class EmissionCalculatorServiceTests
    {
        private Mock<IMeasurementsApiClient> _measurementsClientMock;
        private Mock<IEmissionsApiClient> _emissionsClientMock;
        private Mock<ILogger<EmissionCalculatorService>> _loggerMock;
        private Mock<TimeProvider> _timeProviderMock;
        private EmissionCalculatorService _service;

        [SetUp]
        public void SetUp()
        {
            _measurementsClientMock = new Mock<IMeasurementsApiClient>();
            _emissionsClientMock = new Mock<IEmissionsApiClient>();
            _loggerMock = new Mock<ILogger<EmissionCalculatorService>>();
            _timeProviderMock = new Mock<TimeProvider>();

            _service = new EmissionCalculatorService(
                _measurementsClientMock.Object,
                _emissionsClientMock.Object,
                _loggerMock.Object,
                _timeProviderMock.Object
            );
        }

        private async IAsyncEnumerable<T> GetAsyncEnumerable<T>(List<T> items)
        {
            foreach (var item in items)
            {
                yield return item;
                await Task.Delay(1);
            }
        }

        [Test]
        public async Task CalculateTotalEmissionsAsync_WithValidData_ShouldReturnResult()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;
            var now = DateTimeOffset.FromUnixTimeSeconds(to + 1000);

            _timeProviderMock.Setup(x => x.GetUtcNow()).Returns(now);

            var measurements = new List<MeasurementData>
            {
                new(from + 60, 2000),
                new(from + 900, 4000)
            };

            var emissions = new List<EmissionData>
            {
                new(from, 0.3),
                new(from + 900, 0.1)
            };

            _measurementsClientMock
                .Setup(x => x.GetMeasurementsAsync(userId, from, to, It.IsAny<CancellationToken>()))
                .Returns(GetAsyncEnumerable(measurements));

            _emissionsClientMock
                .Setup(x => x.GetEmissionFactorsAsync(from, to, It.IsAny<CancellationToken>()))
                .Returns(GetAsyncEnumerable(emissions));

            // Act
            var result = await _service.CalculateTotalEmissionsAsync(userId, from, to, CancellationToken.None);

            // Assert
            Assert.That(result.Value, Is.GreaterThan(0));
        }

        [Test]
        public async Task CalculateTotalEmissionsAsync_WhenToIsInFuture_ShouldCapToNow()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1800000000L;
            var now = 1700085600L;

            _timeProviderMock.Setup(x => x.GetUtcNow()).Returns(DateTimeOffset.FromUnixTimeSeconds(now));

            _measurementsClientMock
                .Setup(x => x.GetMeasurementsAsync(userId, from, now, It.IsAny<CancellationToken>()))
                .Returns(GetAsyncEnumerable(new List<MeasurementData>()));

            _emissionsClientMock
                .Setup(x => x.GetEmissionFactorsAsync(from, now, It.IsAny<CancellationToken>()))
                .Returns(GetAsyncEnumerable(new List<EmissionData>()));

            // Act
            await _service.CalculateTotalEmissionsAsync(userId, from, to, CancellationToken.None);

            // Assert
            _measurementsClientMock.Verify(
                x => x.GetMeasurementsAsync(userId, from, now, It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
