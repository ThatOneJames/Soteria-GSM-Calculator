using SoteriaCalculator.Api.Models;

namespace SoteriaCalculator.Api.Services;

public interface IPremiumCalculationService
{
    PremiumResponse Calculate(PremiumRequest request);
}
