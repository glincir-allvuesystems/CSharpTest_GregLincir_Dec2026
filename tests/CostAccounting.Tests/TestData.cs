using CostAccounting.Business;
using CostAccounting.Data;
using CostAccounting.Domain;

namespace CostAccounting.Tests;

internal static class TestData
{
    public static DateOnly D(int month, int day = 1) => new(2026, month, day);

    public static PurchaseLot Lot(int month, decimal shares, decimal price, int day = 1) =>
        new(D(month, day), shares, price);

    /// <summary>The exercise lots: 100@20 (Jan), 150@30 (Feb), 120@10 (Mar).</summary>
    public static InMemoryLotRepository DefaultRepo() => new(SeedData.CreateDefaultLots(2026));

    public static SaleCalculationService ServiceFor(ILotRepository repo) =>
        new(repo, new ICostingStrategy[] { new FifoCostingStrategy() });

    public static SaleCalculationService DefaultService() => ServiceFor(DefaultRepo());
}
