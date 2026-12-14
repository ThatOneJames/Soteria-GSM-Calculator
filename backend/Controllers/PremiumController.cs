using Microsoft.AspNetCore.Mvc;
using SoteriaCalculator.Api.Models;
using SoteriaCalculator.Api.Services;

namespace SoteriaCalculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PremiumController : ControllerBase
{
    private readonly IPremiumCalculationService _calculationService;

    public PremiumController(IPremiumCalculationService calculationService)
    {
        _calculationService = calculationService;
    }

    [HttpPost("calculate")]
    public ActionResult<PremiumResponse> Calculate([FromBody] PremiumRequest request)
    {
        try
        {
            var result = _calculationService.Calculate(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
