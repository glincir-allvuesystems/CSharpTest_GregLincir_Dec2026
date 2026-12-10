using CostAccounting.Business;
using CostAccounting.Data;
using CostAccounting.Domain;
using static CostAccounting.Tests.TestData;

namespace CostAccounting.Tests;

public class SaleCalculationServiceTests
{
    private const decimal Tolerance = 0.0000001m;

    private static void AssertClose(decimal expected, decimal? actual)
    {
        Assert.NotNull(actual);
        Assert.InRange(actual!.Value, expected - Tolerance, expected + Tolerance);
    }

    // ---------- Business-spec scenarios on the exercise lots ----------

    [Fact]
    public void Sell150At40_SpansTwoLots_MatchesSpecExample()
    {
        var r = DefaultService().Calculate(new SaleRequest(150, 40));

        Assert.Equal(220, r.RemainingShares);                 // 370 - 150
        AssertClose(3500m / 150m, r.CostBasisPerShareSold);   // $23.33
        AssertClose(4200m / 220m, r.CostBasisPerShareRemaining); // 100@30 + 120@10
        Assert.Equal(2500m, r.TotalProfit);                   // 100*(40-20) + 50*(40-30)
        Assert.Equal(6000m, r.TotalProceeds);
        Assert.Equal(3500m, r.TotalCostBasis);
        Assert.Collection(r.Allocations,
            a => { Assert.Equal(100, a.Shares); Assert.Equal(20m, a.Lot.PricePerShare); },
            a => { Assert.Equal(50, a.Shares); Assert.Equal(30m, a.Lot.PricePerShare); });
    }

    [Fact]
    public void SellExactlyFirstLot_UsesOnlyFirstLot()
    {
        var r = DefaultService().Calculate(new SaleRequest(100, 40));

        Assert.Equal(270, r.RemainingShares);
        Assert.Equal(20m, r.CostBasisPerShareSold);
        AssertClose(5700m / 270m, r.CostBasisPerShareRemaining);
        Assert.Equal(2000m, r.TotalProfit);
        Assert.Single(r.Allocations);
    }

    [Fact]
    public void SellOneShareOverFirstLot_TouchesSecondLot()
    {
        var r = DefaultService().Calculate(new SaleRequest(101, 30));

        Assert.Equal(2030m, r.TotalCostBasis);       // 100*20 + 1*30
        Assert.Equal(2, r.Allocations.Count);
        Assert.Equal(1, r.Allocations[1].Shares);
    }

    [Fact]
    public void SellOneShareFromFirstLot()
    {
        var r = DefaultService().Calculate(new SaleRequest(1, 25));

        Assert.Equal(369, r.RemainingShares);
        Assert.Equal(20m, r.CostBasisPerShareSold);
        Assert.Equal(5m, r.TotalProfit);
    }

    [Fact]
    public void SellFirstTwoLots_RemainingBasisIsThirdLot()
    {
        var r = DefaultService().Calculate(new SaleRequest(250, 40));

        Assert.Equal(120, r.RemainingShares);
        Assert.Equal(26m, r.CostBasisPerShareSold);        // 6500 / 250
        Assert.Equal(10m, r.CostBasisPerShareRemaining);
        Assert.Equal(3500m, r.TotalProfit);
    }

    [Fact]
    public void SellOneShareIntoThirdLot()
    {
        var r = DefaultService().Calculate(new SaleRequest(251, 40));

        Assert.Equal(119, r.RemainingShares);
        Assert.Equal(6510m, r.TotalCostBasis);
        Assert.Equal(10m, r.CostBasisPerShareRemaining);
        Assert.Equal(3, r.Allocations.Count);
    }

    [Fact]
    public void SellEverything_NoRemainingBasis_AndLossReported()
    {
        var r = DefaultService().Calculate(new SaleRequest(370, 5));

        Assert.Equal(0, r.RemainingShares);
        Assert.Null(r.CostBasisPerShareRemaining);
        AssertClose(7700m / 370m, r.CostBasisPerShareSold);
        Assert.Equal(1850m - 7700m, r.TotalProfit);
        Assert.True(r.TotalProfit < 0);
    }

    [Fact]
    public void SellAtZeroPrice_IsValid_LossEqualsCost()
    {
        var r = DefaultService().Calculate(new SaleRequest(100, 0));

        Assert.Equal(-2000m, r.TotalProfit);
        Assert.Equal(0m, r.TotalProceeds);
    }

    [Fact]
    public void SellAtCostBasis_ProfitIsZero()
    {
        var r = DefaultService().Calculate(new SaleRequest(100, 20));

        Assert.Equal(0m, r.TotalProfit);
    }

    [Fact]
    public void SellBelowCost_IsLoss()
    {
        var r = DefaultService().Calculate(new SaleRequest(100, 15));

        Assert.Equal(-500m, r.TotalProfit);
    }

    [Fact]
    public void FractionalShares_AreSupported()
    {
        var r = DefaultService().Calculate(new SaleRequest(0.5m, 40));

        Assert.Equal(369.5m, r.RemainingShares);
        Assert.Equal(20m, r.CostBasisPerShareSold);
        Assert.Equal(10m, r.TotalProfit);
    }

    [Fact]
    public void FractionalShares_SpanningLotBoundary()
    {
        var r = DefaultService().Calculate(new SaleRequest(100.25m, 40));

        Assert.Equal(2 , r.Allocations.Count);
        Assert.Equal(0.25m, r.Allocations[1].Shares);
        Assert.Equal(2000m + 7.5m, r.TotalCostBasis);
    }

    [Fact]
    public void VerySmallFraction_DoesNotLosePrecision()
    {
        var r = DefaultService().Calculate(new SaleRequest(0.0001m, 40));

        Assert.Equal(369.9999m, r.RemainingShares);
        Assert.Equal(20m, r.CostBasisPerShareSold);
    }

    [Fact]
    public void HighPrecisionPrice_IsNotRoundedByBusinessLayer()
    {
        var r = DefaultService().Calculate(new SaleRequest(100, 20.123456m));

        Assert.Equal(12.3456m, r.TotalProfit);
    }

    // ---------- Validation / unexpected input ----------

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.0001)]
    public void NonPositiveShares_Rejected(double shares)
    {
        var ex = Assert.Throws<SaleCalculationException>(() =>
            DefaultService().Calculate(new SaleRequest((decimal)shares, 40)));
        Assert.Contains("greater than zero", ex.Message);
    }

    [Fact]
    public void NegativeShares_MaxNegative_Rejected() =>
        Assert.Throws<SaleCalculationException>(() =>
            DefaultService().Calculate(new SaleRequest(decimal.MinValue, 40)));

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void NegativePrice_Rejected(double price)
    {
        var ex = Assert.Throws<SaleCalculationException>(() =>
            DefaultService().Calculate(new SaleRequest(10, (decimal)price)));
        Assert.Contains("negative", ex.Message);
    }

    [Fact]
    public void MoreSharesThanOwned_ThrowsWithDetails()
    {
        var ex = Assert.Throws<InsufficientSharesException>(() =>
            DefaultService().Calculate(new SaleRequest(371, 40)));

        Assert.Equal(371, ex.Requested);
        Assert.Equal(370, ex.Available);
    }

    [Fact]
    public void SharesJustAboveOwned_Fractional_Rejected() =>
        Assert.Throws<InsufficientSharesException>(() =>
            DefaultService().Calculate(new SaleRequest(370.0001m, 40)));

    [Fact]
    public void MaxDecimalShares_Rejected_AsInsufficient() =>
        Assert.Throws<InsufficientSharesException>(() =>
            DefaultService().Calculate(new SaleRequest(decimal.MaxValue, 40)));

    [Fact]
    public void NoLotsAtAll_AnySale_Rejected()
    {
        var service = ServiceFor(new InMemoryLotRepository());

        var ex = Assert.Throws<InsufficientSharesException>(() => service.Calculate(new SaleRequest(1, 40)));
        Assert.Equal(0, ex.Available);
    }

    [Fact]
    public void PriceOverflow_IsWrappedAsBusinessException() =>
        Assert.Throws<SaleCalculationException>(() =>
            DefaultService().Calculate(new SaleRequest(2, decimal.MaxValue)));

    [Fact]
    public void LotCostOverflow_IsWrappedAsBusinessException()
    {
        var repo = new InMemoryLotRepository(new[] { Lot(1, 1e15m, 1e15m) }); // cost 1e30 > decimal range
        var ex = Assert.Throws<SaleCalculationException>(() =>
            ServiceFor(repo).Calculate(new SaleRequest(1, 1)));
        Assert.IsType<OverflowException>(ex.InnerException);
    }

    [Fact]
    public void UndefinedCostingMethod_Rejected() =>
        Assert.Throws<SaleCalculationException>(() =>
            DefaultService().Calculate(new SaleRequest(1, 1, (CostingMethod)99)));

    [Fact]
    public void MethodWithoutRegisteredStrategy_Rejected()
    {
        var service = new SaleCalculationService(DefaultRepo(), Array.Empty<ICostingStrategy>());

        Assert.Throws<SaleCalculationException>(() => service.Calculate(new SaleRequest(1, 1)));
    }

    [Fact]
    public void NullRequest_Throws() =>
        Assert.Throws<ArgumentNullException>(() => DefaultService().Calculate(null!));

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new SaleCalculationService(null!, Array.Empty<ICostingStrategy>()));
        Assert.Throws<ArgumentNullException>(() => new SaleCalculationService(DefaultRepo(), null!));
    }

    // ---------- Ordering / state behaviour ----------

    [Fact]
    public void LotsAddedOutOfOrder_AreStillSoldOldestFirst()
    {
        var repo = new InMemoryLotRepository(new[]
        {
            Lot(3, 120, 10),   // inserted first but newest
            Lot(1, 100, 20),
            Lot(2, 150, 30),
        });

        var r = ServiceFor(repo).Calculate(new SaleRequest(150, 40));

        Assert.Equal(2500m, r.TotalProfit);
    }

    [Fact]
    public void LotsOnSameDate_TieBreakByInsertionOrder()
    {
        var repo = new InMemoryLotRepository(new[]
        {
            Lot(1, 10, 100, day: 5),
            Lot(1, 10, 200, day: 5),
        });

        var r = ServiceFor(repo).Calculate(new SaleRequest(10, 300));

        Assert.Equal(100m, r.CostBasisPerShareSold);
    }

    [Fact]
    public void Calculation_DoesNotMutateLots_RepeatedCallsGiveSameAnswer()
    {
        var repo = DefaultRepo();
        var service = ServiceFor(repo);

        var first = service.Calculate(new SaleRequest(150, 40));
        var second = service.Calculate(new SaleRequest(150, 40));

        Assert.Equal(first.TotalProfit, second.TotalProfit);
        Assert.Equal(first.RemainingShares, second.RemainingShares);
        Assert.Equal(370, repo.GetAll().Sum(l => l.Shares));
    }

    [Fact]
    public void DifferentInputsAgainstSameLots_AreIndependent()
    {
        var service = DefaultService();

        var big = service.Calculate(new SaleRequest(370, 40));
        var small = service.Calculate(new SaleRequest(10, 40));

        Assert.Equal(0, big.RemainingShares);
        Assert.Equal(360, small.RemainingShares);
    }

    [Fact]
    public void LotAddedLater_IsIncludedInNextCalculation()
    {
        var repo = DefaultRepo();
        var service = ServiceFor(repo);
        repo.Add(Lot(4, 50, 100));

        var r = service.Calculate(new SaleRequest(420, 40));

        Assert.Equal(0, r.RemainingShares);
        Assert.Equal(7700m + 5000m, r.TotalCostBasis);
    }

    [Fact]
    public void RemainingBasis_ConsistentWithTotals()
    {
        var r = DefaultService().Calculate(new SaleRequest(175, 33.33m));

        var remainingCost = 7700m - r.TotalCostBasis;
        AssertClose(remainingCost / r.RemainingShares, r.CostBasisPerShareRemaining);
    }
}
