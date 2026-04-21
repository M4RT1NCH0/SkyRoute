namespace SkyRoute.Application.Flights.Pricing;

// BudgetWings: max(baseFare × 0.90, 29.99), 10% discount with floor at USD 29.99
public class BudgetWingsPricingStrategy : IPricingStrategy
{
    private const decimal FloorPrice = 29.99m;

    public decimal Apply(decimal baseFare) =>
        Math.Max(Math.Round(baseFare * 0.90m, 2, MidpointRounding.AwayFromZero), FloorPrice);
}
