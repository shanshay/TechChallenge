using Microsoft.AspNetCore.Mvc;
using TechChallenge.Calculator.Application.Services;

namespace TechChallenge.Calculator.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        private readonly IEmissionCalculatorService _calculatorService;
        private readonly ILogger<CalculatorController> _logger;

        public CalculatorController(
            IEmissionCalculatorService calculatorService,
            ILogger<CalculatorController> logger)
        {
            _calculatorService = calculatorService;
            _logger = logger;
        }

        [HttpGet("emissions/{userId}")]
        public async Task<ActionResult<double>> CalculateEmissions(
            [FromRoute] string userId,
            [FromQuery] long from,
            [FromQuery] long to,
            CancellationToken cancellationToken)
        {
            try
            {
                if (from >= to)
                    return BadRequest("From must be less than to");

                var result = await _calculatorService.CalculateTotalEmissionsAsync(
                    userId.ToLower(), from, to, cancellationToken);

                return Ok(result.ToRoundedValue());
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "External API error");
                return StatusCode(503, "External service unavailable");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("health")]
        public IActionResult Health() => Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            service = "calculator-api"
        });
    }
}
