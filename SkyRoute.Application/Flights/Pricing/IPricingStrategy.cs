namespace SkyRoute.Application.Flights.Pricing;

public interface IPricingStrategy
{
    decimal Apply(decimal baseFare);
}
