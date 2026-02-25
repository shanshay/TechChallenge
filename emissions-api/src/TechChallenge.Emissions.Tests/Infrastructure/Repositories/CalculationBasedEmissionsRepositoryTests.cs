using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using TechChallenge.DataSimulator;
using TechChallenge.Emissions.Domain.Entities;
using TechChallenge.Emissions.Infrastructure.Repositories;

namespace TechChallenge.Emissions.Tests.Infrastructure.Repositories
{
    [TestFixture]
    public class CalculationBasedEmissionsRepositoryTests
    {
        private Mock<IPointsProvider> _pointsProviderMock;
        private Mock<TimeProvider> _timeProviderMock;
        private Mock<ILogger<CalculationBasedEmissionsRepository>> _loggerMock;
        private CalculationBasedEmissionsRepository _repository;

        [SetUp]
        public void SetUp()
        {
            _pointsProviderMock = new Mock<IPointsProvider>();
            _timeProviderMock = new Mock<TimeProvider>();
            _loggerMock = new Mock<ILogger<CalculationBasedEmissionsRepository>>();

            _repository = new CalculationBasedEmissionsRepository(
                _pointsProviderMock.Object,
                _timeProviderMock.Object,
                _loggerMock.Object
            );
        }

        [Test]
        public async Task GetAsync_ShouldReturnEmissionsFromPointsProvider()
        {
            // Arrange
            var from = 1700000000L;
            var to = 1700003600L;
            var now = DateTimeOffset.FromUnixTimeSeconds(to + 86400);

            _timeProviderMock.Setup(x => x.GetUtcNow()).Returns(now);

            var points = new List<Point>
            {
                new Point(from, 0.3),
                new Point(from + 900, 0.35),
                new Point(from + 1800, 0.4)
            };

            _pointsProviderMock
                .Setup(x => x.GetPoints(from, to, It.IsAny<int>(), It.IsAny<double>()))
                .Returns(points);

            // Act
            var results = new List<Emission>();
            await foreach (var emission in _repository.GetAsync(from, to, CancellationToken.None))
            {
                results.Add(emission);
            }

            // Assert
            Assert.That(results.Count, Is.EqualTo(3));
            Assert.Multiple(() =>
            {
                Assert.That(results[0].Timestamp, Is.EqualTo(from));
                Assert.That(results[0].KgPerWattHr, Is.EqualTo(0.3));

                Assert.That(results[1].Timestamp, Is.EqualTo(from + 900));
                Assert.That(results[1].KgPerWattHr, Is.EqualTo(0.35));

                Assert.That(results[2].Timestamp, Is.EqualTo(from + 1800));
                Assert.That(results[2].KgPerWattHr, Is.EqualTo(0.4));
            });
        }

        [Test]
        public async Task GetAsync_WhenToIsAfterDataLimit_ShouldCapToDataLimit()
        {
            // Arrange
            var from = 1700000000L;
            var to = 1800000000L;
            var now = DateTimeOffset.FromUnixTimeSeconds(1700085600L);
            var expectedTo = now.AddDays(1).ToUnixTimeSeconds();

            _timeProviderMock.Setup(x => x.GetUtcNow()).Returns(now);

            // Act
            await foreach (var _ in _repository.GetAsync(from, to, CancellationToken.None))
            {
            }

            // Assert
            _pointsProviderMock.Verify(
                x => x.GetPoints(from, expectedTo, It.IsAny<int>(), It.IsAny<double>()),
                Times.Once);
        }
    }
}
