using SkyRoute.Application.Flights.Pricing;
using Xunit;

namespace SkyRoute.Tests.Pricing;

public class BudgetWingsPricingStrategyTests
{
    private readonly BudgetWingsPricingStrategy _sut = new();

    [Theory]
    [InlineData(100.00, 90.00)]     // 100 × 0.90 = 90.00, above floor
    [InlineData(200.00, 180.00)]    // 200 × 0.90 = 180.00
    [InlineData(33.33, 30.00)]      // 33.33 × 0.90 = 29.997 → rounds to 30.00, above floor
    [InlineData(20.00, 29.99)]      // 20 × 0.90 = 18.00 → below floor, return 29.99
    [InlineData(0.00, 29.99)]       // 0 × 0.90 = 0 → floor
    [InlineData(29.99, 29.99)]      // 29.99 × 0.90 = 26.991 → below floor, return 29.99
    public void Apply_ReturnsDiscountedOrFloorPrice(decimal baseFare, decimal expected)
    {
        var result = _sut.Apply(baseFare);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Apply_FloorEnforcedAt29_99()
    {
        // Any base fare below 33.32 will produce a discounted price below 29.99
        var result = _sut.Apply(10.00m);
        Assert.Equal(29.99m, result);
    }

    [Fact]
    public void Apply_ExactFloorBoundary()
    {
        // baseFare = 33.32: 33.32 × 0.90 = 29.988 → rounds to 29.99 (MidpointRounding.AwayFromZero)
        var result = _sut.Apply(33.32m);
        Assert.Equal(29.99m, result);
    }
}
