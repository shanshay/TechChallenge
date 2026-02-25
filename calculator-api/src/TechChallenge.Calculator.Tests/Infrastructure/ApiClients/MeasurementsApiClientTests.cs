using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using NUnit.Framework;
using System.Net;
using System.Text.Json;
using TechChallenge.Calculator.Domain.Entities;
using TechChallenge.Calculator.Infrastructure.ApiClients;

namespace TechChallenge.Calculator.Tests.Infrastructure.ApiClients
{
    [TestFixture]
    public class MeasurementsApiClientTests
    {
        private Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private HttpClient _httpClient;
        private Mock<ILogger<MeasurementsApiClient>> _loggerMock;
        private MeasurementsApiClient _client;

        [SetUp]
        public void SetUp()
        {
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object)
            {
                BaseAddress = new Uri("http://localhost:5000")
            };
            _loggerMock = new Mock<ILogger<MeasurementsApiClient>>();
            _client = new MeasurementsApiClient(_httpClient, _loggerMock.Object);
        }

        [Test]
        public async Task GetMeasurementsAsync_ShouldReturnMeasurements()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;

            var expectedData = new[]
            {
                new { Timestamp = from + 60, Watts = 1000.0 },
                new { Timestamp = from + 120, Watts = 2000.0 },
                new { Timestamp = from + 180, Watts = 1500.0 }
            };

            var responseContent = JsonSerializer.Serialize(expectedData);

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent)
                });

            // Act
            var results = new List<MeasurementData>();
            await foreach (var m in _client.GetMeasurementsAsync(userId, from, to, CancellationToken.None))
            {
                results.Add(m);
            }

            // Assert
            Assert.That(results.Count, Is.EqualTo(3));
            Assert.Multiple(() =>
            {
                Assert.That(results[0].Timestamp.Value, Is.EqualTo(from + 60));
                Assert.That(results[0].Watts.Value, Is.EqualTo(1000.0));

                Assert.That(results[1].Timestamp.Value, Is.EqualTo(from + 120));
                Assert.That(results[1].Watts.Value, Is.EqualTo(2000.0));

                Assert.That(results[2].Timestamp.Value, Is.EqualTo(from + 180));
                Assert.That(results[2].Watts.Value, Is.EqualTo(1500.0));
            });
        }

        [Test]
        public async Task GetMeasurementsAsync_WhenApiReturnsEmpty_ShouldReturnEmpty()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;

            var responseContent = JsonSerializer.Serialize(Array.Empty<object>());

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent)
                });

            // Act
            var results = new List<MeasurementData>();
            await foreach (var m in _client.GetMeasurementsAsync(userId, from, to, CancellationToken.None))
            {
                results.Add(m);
            }

            // Assert
            Assert.That(results, Is.Empty);
        }

        [Test]
        public void GetMeasurementsAsync_WhenApiReturnsError_ShouldThrow()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.InternalServerError
                });

            // Act & Assert
            var ex = Assert.ThrowsAsync<HttpRequestException>(async () =>
            {
                await foreach (var _ in _client.GetMeasurementsAsync(userId, from, to, CancellationToken.None))
                { }
            });
        }

        [Test]
        public async Task GetMeasurementsAsync_WithRetry_ShouldSucceedAfterFailures()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;

            var expectedData = new[]
            {
                new { Timestamp = from + 60, Watts = 1000.0 }
            };

            var responseContent = JsonSerializer.Serialize(expectedData);

            var callCount = 0;

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns(() =>
                {
                    callCount++;
                    if (callCount < 3)
                    {
                        return Task.FromResult(new HttpResponseMessage
                        {
                            StatusCode = HttpStatusCode.ServiceUnavailable
                        });
                    }

                    return Task.FromResult(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(responseContent)
                    });
                });

            // Act
            var results = new List<MeasurementData>();
            await foreach (var m in _client.GetMeasurementsAsync(userId, from, to, CancellationToken.None))
            {
                results.Add(m);
            }

            // Assert
            Assert.That(callCount, Is.EqualTo(3));
            Assert.That(results.Count, Is.EqualTo(1));
        }

        [Test]
        public void GetMeasurementsAsync_WithCancellation_ShouldThrow()
        {
            // Arrange
            var userId = "alpha";
            var from = 1700000000L;
            var to = 1700003600L;

            var expectedData = new[]
            {
                new { Timestamp = from + 60, Watts = 1000.0 }
            };

            var responseContent = JsonSerializer.Serialize(expectedData);

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent)
                });

            var cts = new CancellationTokenSource();
            cts.Cancel();

            // Act & Assert
            var ex = Assert.ThrowsAsync<OperationCanceledException>(async () =>
            {
                await foreach (var _ in _client.GetMeasurementsAsync(userId, from, to, cts.Token))
                { }
            });
        }
    }
}
