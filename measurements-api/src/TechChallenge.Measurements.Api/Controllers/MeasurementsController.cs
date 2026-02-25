
using Microsoft.AspNetCore.Mvc;
using TechChallenge.ChaosMonkey;
using TechChallenge.Common.Exceptions;
using TechChallenge.Measurements.Application.DTOs;
using TechChallenge.Measurements.Domain.Interfaces;

namespace TechChallenge.Measurements.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MeasurementsController : ControllerBase
    {
        private readonly IMeasurementsRepository _repository;
        private readonly IChaosMonkey _chaosMonkey;
        private readonly ILogger<MeasurementsController> _logger;

        public MeasurementsController(
            IMeasurementsRepository repository,
            IChaosMonkey chaosMonkey,
            ILogger<MeasurementsController> logger)
        {
            _repository = repository;
            _chaosMonkey = chaosMonkey;
            _logger = logger;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IAsyncEnumerable<MeasurementResponse>>> GetMeasurements(
            [FromRoute] string userId,
            [FromQuery] long from,
            [FromQuery] long to,
            CancellationToken cancellationToken)
        {
            using var _ = _logger.BeginScope(new Dictionary<string, object>
            {
                ["userId"] = userId,
                ["from"] = from,
                ["to"] = to,
            });

            try
            {
                await _chaosMonkey.UnleashChaos();

                if (from >= to)
                    return BadRequest("Invalid request time frame");

                var measurements = _repository
                    .GetMeasurementsAsync(userId, from, to, cancellationToken)
                    .SelectAwait(m => ValueTask.FromResult(new MeasurementResponse(m.Timestamp, m.Watts)));

                return Ok(measurements);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
        }
    }
}
