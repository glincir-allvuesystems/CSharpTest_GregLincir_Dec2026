using CostAccounting.Business;
using CostAccounting.Domain;
using static CostAccounting.Tests.TestData;

namespace CostAccounting.Tests;

public class FifoCostingStrategyTests
{
    private readonly FifoCostingStrategy _sut = new();

    [Fact]
    public void Method_IsFifo() => Assert.Equal(CostingMethod.Fifo, _sut.Method);

    [Fact]
    public void Allocate_ConsumesOldestFirst()
    {
        var lots = new[] { Lot(3, 5, 1), Lot(1, 5, 2), Lot(2, 5, 3) };

        var result = _sut.Allocate(lots, 7);

        Assert.Equal(new[] { 2m, 3m }, result.Select(a => a.Lot.PricePerShare));
        Assert.Equal(new[] { 5m, 2m }, result.Select(a => a.Shares));
    }

    [Fact]
    public void Allocate_ExactLotBoundary_DoesNotCreateEmptyAllocation()
    {
        var lots = new[] { Lot(1, 5, 2), Lot(2, 5, 3) };

        var result = _sut.Allocate(lots, 5);

        Assert.Single(result);
    }

    [Fact]
    public void Allocate_DoesNotReorderOrMutateInput()
    {
        var lots = new[] { Lot(3, 5, 1), Lot(1, 5, 2) };
        var snapshot = lots.ToArray();

        _sut.Allocate(lots, 6);

        Assert.Equal(snapshot, lots);
    }

    [Fact]
    public void Allocate_InsufficientShares_Throws() =>
        Assert.Throws<InsufficientSharesException>(() => _sut.Allocate(new[] { Lot(1, 5, 2) }, 6));

    [Fact]
    public void Allocate_EmptyLots_Throws() =>
        Assert.Throws<InsufficientSharesException>(() => _sut.Allocate(Array.Empty<PurchaseLot>(), 1));

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Allocate_NonPositiveShares_Throws(int shares) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.Allocate(new[] { Lot(1, 5, 2) }, shares));

    [Fact]
    public void Allocate_NullLots_Throws() =>
        Assert.Throws<ArgumentNullException>(() => _sut.Allocate(null!, 1));
}
