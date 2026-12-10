using CostAccounting.Business;
using CostAccounting.Presentation;
using static CostAccounting.Tests.TestData;

namespace CostAccounting.Tests;

/// <summary>End-to-end tests through the presentation, business and data layers using scripted input.</summary>
public class ConsoleAppTests
{
    private static string Run(params string[] lines)
    {
        var repo = DefaultRepo();
        var input = new StringReader(string.Join(Environment.NewLine, lines));
        var output = new StringWriter();

        new ConsoleApp(ServiceFor(repo), new LotService(repo), input, output).Run();

        return output.ToString();
    }

    [Fact]
    public void HappyPath_SpecExample()
    {
        var output = Run("150", "40", "q");

        Assert.Contains("$2,500.00", output);
        Assert.Contains("$23.33", output);
        Assert.Contains("220", output);
        Assert.DoesNotContain("Error", output);
    }

    [Fact]
    public void MultipleCalculations_OnSameLotData()
    {
        var output = Run("150", "40", "100", "40", "q");

        Assert.Contains("$2,500.00", output);   // first sale
        Assert.Contains("$2,000.00", output);   // second sale, lots unchanged by first
    }

    [Fact]
    public void NonNumericShares_Reprompts_ThenSucceeds()
    {
        var output = Run("abc", "", "150", "40", "q");

        Assert.Equal(2, CountOf(output, "Error:"));
        Assert.Contains("$2,500.00", output);
    }

    [Fact]
    public void NonNumericPrice_Reprompts_WithoutReaskingShares()
    {
        var output = Run("150", "free", "40", "q");

        // Shares prompted once per loop iteration (initial + one after the sale), not again for the bad price.
        Assert.Equal(2, CountOf(output, "Shares to sell:"));
        Assert.Contains("not a valid number for price", output);
        Assert.Contains("$2,500.00", output);
    }

    [Fact]
    public void TooManyShares_ShowsError_AndContinues()
    {
        var output = Run("1000", "40", "150", "40", "q");

        Assert.Contains("only 370 available", output);
        Assert.Contains("$2,500.00", output);
    }

    [Theory]
    [InlineData("0", "40", "greater than zero")]
    [InlineData("-10", "40", "greater than zero")]
    [InlineData("10", "-40", "negative")]
    public void BusinessRuleViolations_ShowFriendlyError(string shares, string price, string expected)
    {
        var output = Run(shares, price, "q");

        Assert.Contains("Error: ", output);
        Assert.Contains(expected, output);
    }

    [Fact]
    public void ZeroPrice_Allowed_ShowsLoss()
    {
        var output = Run("100", "0", "q");

        Assert.Contains("loss", output);
        Assert.Contains("-$2,000.00", output);
    }

    [Fact]
    public void PriceWithDollarSign_Accepted()
    {
        var output = Run("150", "$40.00", "q");

        Assert.Contains("$2,500.00", output);
    }

    [Theory]
    [InlineData("q")]
    [InlineData("Q")]
    [InlineData("quit")]
    [InlineData("  EXIT  ")]
    public void QuitWords_AtSharesPrompt_Exit(string word)
    {
        var output = Run(word);

        Assert.DoesNotContain("Remaining shares", output);
    }

    [Fact]
    public void Quit_AtPricePrompt_Exits()
    {
        var output = Run("150", "q");

        Assert.DoesNotContain("Remaining shares", output);
    }

    [Fact]
    public void EndOfInput_ExitsCleanly_NoException()
    {
        var output = Run(); // empty stdin => ReadLine returns null

        Assert.Contains("Shares to sell:", output);
    }

    [Fact]
    public void EndOfInput_MidPrompt_ExitsCleanly() => Run("150");

    [Fact]
    public void VeryLongGarbageLine_IsHandled()
    {
        var output = Run(new string('9', 10_000), "150", "40", "q");

        Assert.Contains("not a valid number", output);
        Assert.Contains("$2,500.00", output);
    }

    [Fact]
    public void OverflowingPrice_ShowsError_NotCrash()
    {
        var output = Run("2", "79228162514264337593543950335", "q");

        Assert.Contains("too large", output);
    }

    [Fact]
    public void ShowsLotsOnEachCycle()
    {
        var output = Run("10", "40", "q");

        Assert.Equal(2, CountOf(output, "Purchase lots:"));
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        var repo = DefaultRepo();
        var sales = ServiceFor(repo);
        var lots = new LotService(repo);

        Assert.Throws<ArgumentNullException>(() => new ConsoleApp(null!, lots, TextReader.Null, TextWriter.Null));
        Assert.Throws<ArgumentNullException>(() => new ConsoleApp(sales, null!, TextReader.Null, TextWriter.Null));
        Assert.Throws<ArgumentNullException>(() => new ConsoleApp(sales, lots, null!, TextWriter.Null));
        Assert.Throws<ArgumentNullException>(() => new ConsoleApp(sales, lots, TextReader.Null, null!));
    }

    private static int CountOf(string text, string needle)
    {
        var count = 0;
        for (var i = text.IndexOf(needle, StringComparison.Ordinal); i >= 0; i = text.IndexOf(needle, i + needle.Length, StringComparison.Ordinal))
            count++;
        return count;
    }
}
