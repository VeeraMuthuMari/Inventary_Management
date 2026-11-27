using Inventory.Core.Helpers;

namespace Inventory.UnitTests;

public sealed class StockCalculatorTests
{
    [Fact]
    public void WeightedAverageCost_MixesExistingAndInwardCost()
    {
        var cost = StockCalculator.CalculateWeightedAverageCost(
            currentQuantity: 100,
            currentCost: 10,
            inwardQuantity: 50,
            inwardCost: 16);

        Assert.Equal(12m, cost);
    }

    [Fact]
    public void WeightedAverageCost_ReturnsZeroForNoQuantity()
    {
        var cost = StockCalculator.CalculateWeightedAverageCost(0, 0, 0, 25);

        Assert.Equal(0m, cost);
    }

    [Fact]
    public void StockValue_MultipliesQuantityAndCost()
    {
        Assert.Equal(1250m, StockCalculator.CalculateStockValue(125, 10));
    }
}
