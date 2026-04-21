using SkyRoute.Application.Flights.Pricing;
using Xunit;

namespace SkyRoute.Tests.Pricing;

public class GlobalAirPricingStrategyTests
{
    private readonly GlobalAirPricingStrategy _sut = new();

    [Theory]
    [InlineData(750.00, 862.50)]    // 750 × 1.15 = 862.50
    [InlineData(100.00, 115.00)]    // 100 × 1.15 = 115.00
    [InlineData(0.01, 0.01)]        // 0.01 × 1.15 = 0.0115 → rounds to 0.01
    [InlineData(99.999, 115.00)]    // 99.999 × 1.15 = 114.99885 → rounds to 115.00
    public void Apply_ReturnsBaseFareWithFuelSurcharge(decimal baseFare, decimal expected)
    {
        var result = _sut.Apply(baseFare);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Apply_RoundsHalfUp()
    {
        // 1.005 × 1.15 = 1.1557... rounds to 1.16
        var result = _sut.Apply(1.005m);
        Assert.Equal(1.16m, result);
    }
}
