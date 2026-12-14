namespace SoteriaCalculator.Api.Models;

public class PremiumRequest
{
    public decimal SumInsured { get; set; }
    public string VehicleClass { get; set; } = string.Empty;
    public string BodyType { get; set; } = string.Empty;
    public decimal TopUpCommission { get; set; }
}
