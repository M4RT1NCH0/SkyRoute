namespace SkyRoute.Application.Flights.Pricing;

// GlobalAir: baseFare × 1.15 (15% fuel surcharge), rounded half-up to 2 decimals
public class GlobalAirPricingStrategy : IPricingStrategy
{
    public decimal Apply(decimal baseFare) =>
        Math.Round(baseFare * 1.15m, 2, MidpointRounding.AwayFromZero);
}
