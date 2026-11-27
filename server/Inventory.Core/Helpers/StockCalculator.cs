namespace Inventory.Core.Helpers;

public static class StockCalculator
{
    public static decimal CalculateWeightedAverageCost(
        decimal currentQuantity,
        decimal currentCost,
        decimal inwardQuantity,
        decimal inwardCost)
    {
        if (inwardQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(inwardQuantity));

        var totalQuantity = currentQuantity + inwardQuantity;
        return totalQuantity == 0
            ? 0
            : ((currentQuantity * currentCost) + (inwardQuantity * inwardCost)) / totalQuantity;
    }

    public static decimal CalculateStockValue(decimal quantity, decimal weightedAverageCost) =>
        quantity * weightedAverageCost;
}
