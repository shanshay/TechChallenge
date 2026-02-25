using Microsoft.Extensions.Logging;
using Moq;
using TechChallenge.DataSimulator;
using TechChallenge.Measurements.Domain.Entities;
using TechChallenge.Measurements.Infrastructure.Repositories;

namespace TechChallenge.Measurements.Tests.Infrastructure.Repositories
{
    [TestFixture]
    public class CalculationBasedUserHardcodedMeasurementsRepositoryTests
    {
        private Mock<TimeProvider> _timeProviderMock;
        private Mock<IPointsProvider> _pointsProviderMock;
        private Mock<ILogger<CalculationBasedUserHardcodedMeasurementsRepository>> _loggerMock;
        private CalculationBasedUserHardcodedMeasurementsRepository _repository;

        [SetUp]
        public void SetUp()
        {
            _timeProviderMock = new Mock<TimeProvider>();
            _pointsProviderMock = new Mock<IPointsProvider>();
            _loggerMock = new Mock<ILogger<CalculationBasedUserHardcodedMeasurementsRepository>>();

            _repository = new CalculationBasedUserHardcodedMeasurementsRepository(
                _timeProviderMock.Object,
                _pointsProviderMock.Object,
                _loggerMock.Object
            );
        }

        [Test]
        public async Task GetMeasurementsAsync_WithValidUser_ShouldReturnMeasurements()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;
            var now = DateTimeOffset.FromUnixTimeSeconds(to + 1000);

            _timeProviderMock.Setup(x => x.GetUtcNow()).Returns(now);

            var points = new List<Point>
            {
                new Point(from + 60, 100.5),
                new Point(from + 120, 200.3),
                new Point(from + 180, 150.7)
            };

            _pointsProviderMock
                .Setup(x => x.GetPoints(from, to, It.IsAny<int>(), It.IsAny<double>()))
                .Returns(points);

            // Act
            var results = new List<Measurement>();
            await foreach (var m in _repository.GetMeasurementsAsync(userId, from, to, CancellationToken.None))
            {
                results.Add(m);
            }

            // Assert
            Assert.That(results.Count, Is.EqualTo(3));
            Assert.Multiple(() =>
            {
                Assert.That(results[0].UserId, Is.EqualTo(userId));
                Assert.That(results[0].Timestamp, Is.EqualTo(from + 60));
                Assert.That(results[0].Watts, Is.EqualTo(100.5));

                Assert.That(results[1].Timestamp, Is.EqualTo(from + 120));
                Assert.That(results[1].Watts, Is.EqualTo(200.3));

                Assert.That(results[2].Timestamp, Is.EqualTo(from + 180));
                Assert.That(results[2].Watts, Is.EqualTo(150.7));
            });
        }

        [Test]
        public void GetMeasurementsAsync_WithInvalidUser_ShouldThrowNotFoundException()
        {
            // Arrange
            var userId = "invalid_user";
            var from = 1700000000L;
            var to = 1700003600L;

            // Act & Assert
            var ex = Assert.ThrowsAsync<Common.Exceptions.NotFoundException>(async () =>
            {
                await foreach (var _ in _repository.GetMeasurementsAsync(userId, from, to, CancellationToken.None))
                { }
            });

            Assert.That(ex.Message, Is.EqualTo("User was not found"));
        }

        [Test]
        public async Task GetMeasurementsAsync_WhenToIsAfterNow_ShouldCapToNow()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1800000000L; // в будущем
            var now = DateTimeOffset.FromUnixTimeSeconds(1700085600L);

            _timeProviderMock.Setup(x => x.GetUtcNow()).Returns(now);

            _pointsProviderMock
                .Setup(x => x.GetPoints(from, 1700085600L, It.IsAny<int>(), It.IsAny<double>()))
                .Returns(new List<Point>());

            // Act
            await foreach (var _ in _repository.GetMeasurementsAsync(userId, from, to, CancellationToken.None))
            { }

            // Assert
            _pointsProviderMock.Verify(
                x => x.GetPoints(from, 1700085600L, It.IsAny<int>(), It.IsAny<double>()),
                Times.Once);
        }

        [Test]
        public async Task GetMeasurementsAsync_WithCancellation_ShouldThrow()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;
            var now = DateTimeOffset.FromUnixTimeSeconds(to + 1000);
            var cts = new CancellationTokenSource();

            _timeProviderMock.Setup(x => x.GetUtcNow()).Returns(now);

            var points = new List<Point>
            {
                new Point(from + 60, 100.5)
            };

            _pointsProviderMock
                .Setup(x => x.GetPoints(from, to, It.IsAny<int>(), It.IsAny<double>()))
                .Returns(points);

            cts.Cancel();

            // Act & Assert
            var ex = Assert.ThrowsAsync<OperationCanceledException>(async () =>
            {
                await foreach (var _ in _repository.GetMeasurementsAsync(userId, from, to, cts.Token))
                { }
            });
        }
    }
}
