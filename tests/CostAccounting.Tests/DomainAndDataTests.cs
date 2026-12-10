using CostAccounting.Business;
using CostAccounting.Data;
using CostAccounting.Domain;
using static CostAccounting.Tests.TestData;

namespace CostAccounting.Tests;

public class PurchaseLotTests
{
    [Fact]
    public void Valid_ComputesTotalCost() => Assert.Equal(2000m, Lot(1, 100, 20).TotalCost);

    [Fact]
    public void ZeroPrice_IsAllowed() => Assert.Equal(0m, Lot(1, 10, 0).TotalCost);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveShares_Throws(int shares) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Lot(1, shares, 10));

    [Fact]
    public void NegativePrice_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Lot(1, 10, -0.01m));
}

public class LotAllocationTests
{
    [Fact]
    public void Cost_IsSharesTimesLotPrice() => Assert.Equal(150m, new LotAllocation(Lot(1, 10, 30), 5).Cost);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(11)]
    public void SharesOutOfRange_Throws(int shares) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LotAllocation(Lot(1, 10, 30), shares));

    [Fact]
    public void NullLot_Throws() => Assert.Throws<ArgumentNullException>(() => new LotAllocation(null!, 1));
}

public class InMemoryLotRepositoryTests
{
    [Fact]
    public void Empty_ReturnsNoLots() => Assert.Empty(new InMemoryLotRepository().GetAll());

    [Fact]
    public void Add_AppendsInOrder()
    {
        var repo = new InMemoryLotRepository();
        var a = Lot(1, 1, 1);
        var b = Lot(2, 2, 2);

        repo.Add(a);
        repo.Add(b);

        Assert.Equal(new[] { a, b }, repo.GetAll());
    }

    [Fact]
    public void GetAll_ReturnsSnapshot_NotLiveView()
    {
        var repo = DefaultRepo();
        var snapshot = repo.GetAll();

        repo.Add(Lot(4, 1, 1));

        Assert.Equal(3, snapshot.Count);
        Assert.Equal(4, repo.GetAll().Count);
    }

    [Fact]
    public void Add_Null_Throws() => Assert.Throws<ArgumentNullException>(() => new InMemoryLotRepository().Add(null!));

    [Fact]
    public void Seed_Null_Throws() => Assert.Throws<ArgumentNullException>(() => new InMemoryLotRepository(null!));

    [Fact]
    public void ConcurrentAdds_AreAllRecorded()
    {
        var repo = new InMemoryLotRepository();

        Parallel.For(0, 1000, _ => repo.Add(Lot(1, 1, 1)));

        Assert.Equal(1000, repo.GetAll().Count);
    }

    [Fact]
    public void SeedData_MatchesExerciseLots()
    {
        var lots = SeedData.CreateDefaultLots(2026);

        Assert.Collection(lots,
            l => { Assert.Equal((100m, 20m), (l.Shares, l.PricePerShare)); Assert.Equal(1, l.PurchaseDate.Month); },
            l => { Assert.Equal((150m, 30m), (l.Shares, l.PricePerShare)); Assert.Equal(2, l.PurchaseDate.Month); },
            l => { Assert.Equal((120m, 10m), (l.Shares, l.PricePerShare)); Assert.Equal(3, l.PurchaseDate.Month); });
    }
}

public class LotServiceTests
{
    [Fact]
    public void GetLots_OrderedByDate()
    {
        var service = new LotService(new InMemoryLotRepository(new[] { Lot(3, 1, 1), Lot(1, 1, 1), Lot(2, 1, 1) }));

        Assert.Equal(new[] { 1, 2, 3 }, service.GetLots().Select(l => l.PurchaseDate.Month));
    }

    [Fact]
    public void AddLot_PersistsAndReturnsLot()
    {
        var repo = new InMemoryLotRepository();
        var service = new LotService(repo);

        var lot = service.AddLot(D(4), 10, 5);

        Assert.Contains(lot, repo.GetAll());
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(10, -1)]
    public void AddLot_InvalidValues_ThrowBusinessException(int shares, int price) =>
        Assert.Throws<SaleCalculationException>(() => new LotService(new InMemoryLotRepository()).AddLot(D(4), shares, price));

    [Fact]
    public void Constructor_Null_Throws() => Assert.Throws<ArgumentNullException>(() => new LotService(null!));
}
