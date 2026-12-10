using CostAccounting.Business;
using CostAccounting.Presentation;
using static CostAccounting.Tests.TestData;

namespace CostAccounting.Tests;

public class ResultFormatterTests
{
    [Theory]
    [InlineData(0, "$0.00")]
    [InlineData(23.3333333, "$23.33")]
    [InlineData(2500, "$2,500.00")]
    [InlineData(1234567.891, "$1,234,567.89")]
    [InlineData(-5850, "-$5,850.00")]
    [InlineData(-0.001, "$0.00")]       // no "-$0.00"
    [InlineData(0.005, "$0.01")]        // away-from-zero
    [InlineData(-0.005, "-$0.01")]
    [InlineData(0.004, "$0.00")]
    public void FormatMoney(double amount, string expected) =>
        Assert.Equal(expected, ResultFormatter.FormatMoney((decimal)amount));

    [Fact]
    public void FormatMoney_ExtremeValues_DoNotThrow()
    {
        Assert.StartsWith("$", ResultFormatter.FormatMoney(decimal.MaxValue));
        Assert.StartsWith("-$", ResultFormatter.FormatMoney(decimal.MinValue + 1));
    }

    [Theory]
    [InlineData(150, "150")]
    [InlineData(1000.5, "1,000.5")]
    [InlineData(0.0001, "0.0001")]
    public void FormatShares(double shares, string expected) =>
        Assert.Equal(expected, ResultFormatter.FormatShares((decimal)shares));

    [Fact]
    public void FormatResult_SpecExample_ContainsAllFourAnswers()
    {
        var text = ResultFormatter.FormatResult(DefaultService().Calculate(new SaleRequest(150, 40)));

        Assert.Contains("220", text);
        Assert.Contains("$23.33", text);
        Assert.Contains("$19.09", text);
        Assert.Contains("$2,500.00", text);
        Assert.Contains("profit", text);
    }

    [Fact]
    public void FormatResult_Loss_IsLabelledLoss()
    {
        var text = ResultFormatter.FormatResult(DefaultService().Calculate(new SaleRequest(100, 10)));

        Assert.Contains("loss", text);
        Assert.Contains("-$1,000.00", text);
    }

    [Fact]
    public void FormatResult_NothingRemaining_ShowsNotApplicable()
    {
        var text = ResultFormatter.FormatResult(DefaultService().Calculate(new SaleRequest(370, 40)));

        Assert.Contains("N/A", text);
    }

    [Fact]
    public void FormatLots_Empty() =>
        Assert.Equal("No lots available.", ResultFormatter.FormatLots(Array.Empty<CostAccounting.Domain.PurchaseLot>()));

    [Fact]
    public void FormatLots_ListsEveryLot()
    {
        var text = ResultFormatter.FormatLots(DefaultRepo().GetAll());

        Assert.Contains("2026-01-01", text);
        Assert.Contains("2026-02-01", text);
        Assert.Contains("2026-03-01", text);
    }
}
