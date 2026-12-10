using CostAccounting.Domain;

namespace CostAccounting.Data;

/// <summary>Hard-coded lots required by the exercise (normally these would come from a database).</summary>
public static class SeedData
{
    public const int DefaultYear = 2026;

    public static IReadOnlyList<PurchaseLot> CreateDefaultLots(int year = DefaultYear) => new[]
    {
        new PurchaseLot(new DateOnly(year, 1, 1), shares: 100, pricePerShare: 20m),
        new PurchaseLot(new DateOnly(year, 2, 1), shares: 150, pricePerShare: 30m),
        new PurchaseLot(new DateOnly(year, 3, 1), shares: 120, pricePerShare: 10m),
    };
}
