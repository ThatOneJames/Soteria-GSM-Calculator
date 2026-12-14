namespace SoteriaCalculator.Api.Models;

public class PremiumResponse
{
    public decimal Deductible { get; set; }
    public decimal OwnDamageTheft { get; set; }
    public decimal ThirdPartyBodilyInjury { get; set; }
    public decimal ThirdPartyPropertyDamage { get; set; }
    public decimal PersonalAccident { get; set; }
    public decimal BasicPremium { get; set; }
    public decimal DocumentaryStamps { get; set; }
    public decimal Vat { get; set; }
    public decimal LocalGovernmentTax { get; set; }
    public decimal RoadSideAssistance { get; set; }
    public decimal GrossPremium { get; set; }
}
