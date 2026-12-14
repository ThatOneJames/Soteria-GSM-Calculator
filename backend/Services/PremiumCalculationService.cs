using SoteriaCalculator.Api.Models;

namespace SoteriaCalculator.Api.Services;

public class PremiumCalculationService : IPremiumCalculationService
{
    private const decimal DocumentaryStampRate = 0.125m;
    private const decimal VatRate = 0.12m;
    private const decimal LocalGovernmentTaxRate = 0.0048m;
    private const decimal RoadSideAssistanceFee = 150m;

    // Fixed Third-Party Liability limit (₱200,000), with its Bodily Injury / Property Damage
    // premiums held constant for every vehicle class, per "tpl-rate.png" (Commercial Vehicle
    // tab shows the same 420.00 / 1,245.00 as Private Car and EV).
    private const decimal ThirdPartyBodilyInjuryAmount = 420m;
    private const decimal ThirdPartyPropertyDamageAmount = 1245m;

    // Fixed issuance rate per vehicle class (OD + AON combined). Agents cannot override this.
    // GSM rates: PC = 1.1%, EV = 1.2%, CV = 1.5%.
    private static readonly Dictionary<string, decimal> IssuanceRateByVehicleClass = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PC"] = 0.011m,
        ["EV"] = 0.012m,
        ["CV"] = 0.015m,
    };

    // Deductible and Personal Accident sum insured, by body type ("Motor With AON (1).xlsx").
    private static readonly Dictionary<string, decimal> DeductibleByBodyType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SEDAN"] = 2000m,
        ["SUV"] = 3000m,
        ["PICK UP"] = 3000m,
        ["VAN"] = 3000m,
        ["COMPACT SUV"] = 3000m,
        ["UV"] = 3000m,
    };

    private static readonly Dictionary<string, decimal> PersonalAccidentSumInsuredByBodyType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SEDAN"] = 250000m,
        ["SUV"] = 350000m,
        ["PICK UP"] = 250000m,
        ["VAN"] = 500000m,
        ["COMPACT SUV"] = 250000m,
        ["UV"] = 350000m,
    };

    public PremiumResponse Calculate(PremiumRequest request)
    {
        if (!IssuanceRateByVehicleClass.TryGetValue(request.VehicleClass, out var issuanceRate))
        {
            throw new ArgumentException($"Unknown vehicle class '{request.VehicleClass}'.");
        }

        if (!DeductibleByBodyType.TryGetValue(request.BodyType, out var deductible) ||
            !PersonalAccidentSumInsuredByBodyType.TryGetValue(request.BodyType, out var personalAccidentSumInsured))
        {
            throw new ArgumentException($"Unknown body type '{request.BodyType}'.");
        }

        decimal thirdPartyBodilyInjury = ThirdPartyBodilyInjuryAmount;
        decimal thirdPartyPropertyDamage = ThirdPartyPropertyDamageAmount;

        decimal ownDamageTheft = issuanceRate * request.SumInsured + request.TopUpCommission;
        decimal personalAccident = personalAccidentSumInsured / 1000m;

        decimal basicPremium = ownDamageTheft + thirdPartyBodilyInjury + thirdPartyPropertyDamage + personalAccident;

        decimal documentaryStamps = Math.Round(basicPremium * DocumentaryStampRate, 2);
        decimal vat = Math.Round(basicPremium * VatRate, 2);
        decimal localGovernmentTax = Math.Round(basicPremium * LocalGovernmentTaxRate, 2);
        decimal roadSideAssistance = RoadSideAssistanceFee;

        decimal grossPremium = basicPremium + documentaryStamps + vat + localGovernmentTax + roadSideAssistance;

        return new PremiumResponse
        {
            Deductible = deductible,
            OwnDamageTheft = ownDamageTheft,
            ThirdPartyBodilyInjury = thirdPartyBodilyInjury,
            ThirdPartyPropertyDamage = thirdPartyPropertyDamage,
            PersonalAccident = personalAccident,
            BasicPremium = basicPremium,
            DocumentaryStamps = documentaryStamps,
            Vat = vat,
            LocalGovernmentTax = localGovernmentTax,
            RoadSideAssistance = roadSideAssistance,
            GrossPremium = grossPremium
        };
    }
}
