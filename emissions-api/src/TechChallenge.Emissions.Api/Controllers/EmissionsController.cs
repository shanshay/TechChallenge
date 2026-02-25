using Microsoft.AspNetCore.Mvc;
using TechChallenge.ChaosMonkey;
using TechChallenge.Common.Exceptions;
using TechChallenge.Emissions.Application.DTOs;
using TechChallenge.Emissions.Domain.Interfaces;

namespace TechChallenge.Emissions.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmissionsController : ControllerBase
    {
        private readonly IEmissionsRepository _repository;
        private readonly IChaosMonkey _chaosMonkey;
        private readonly ILogger<EmissionsController> _logger;

        public EmissionsController(
            IEmissionsRepository repository,
            IChaosMonkey chaosMonkey,
            ILogger<EmissionsController> logger)
        {
            _repository = repository;
            _chaosMonkey = chaosMonkey;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IAsyncEnumerable<EmissionResponse>>> GetEmissions(
            [FromQuery] long from,
            [FromQuery] long to,
            CancellationToken cancellationToken)
        {
            using var _ = _logger.BeginScope(new Dictionary<string, object>
            {
                ["from"] = from,
                ["to"] = to,
            });

            try
            {
                await _chaosMonkey.UnleashChaos();

                if (from >= to)
                    return BadRequest("Invalid request time frame");

                var emissions = _repository
                    .GetAsync(from, to, cancellationToken)
                    .SelectAwait(e => ValueTask.FromResult(new EmissionResponse(e.Timestamp, e.KgPerWattHr)));

                return Ok(emissions);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
        }
    }
}
