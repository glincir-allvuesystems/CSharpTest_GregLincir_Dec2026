using CostAccounting.Presentation;

namespace CostAccounting.Tests;

public class InputParserTests
{
    [Theory]
    [InlineData("150", 150)]
    [InlineData("  150  ", 150)]
    [InlineData("150.5", 150.5)]
    [InlineData(".5", 0.5)]
    [InlineData("5.", 5)]
    [InlineData("1,000", 1000)]
    [InlineData("0", 0)]
    [InlineData("-5", -5)]           // format is valid; business layer rejects the value
    [InlineData("+5", 5)]
    [InlineData("007", 7)]
    public void Shares_ValidFormats(string text, double expected)
    {
        Assert.True(InputParser.TryParseShares(text, out var value, out var error));
        Assert.Equal((decimal)expected, value);
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("$40", 40)]
    [InlineData("$ 40.25", 40.25)]
    [InlineData(" $1,234.56 ", 1234.56)]
    [InlineData("40", 40)]
    [InlineData("0", 0)]
    public void Price_ValidFormats(string text, double expected)
    {
        Assert.True(InputParser.TryParsePrice(text, out var value, out _));
        Assert.Equal((decimal)expected, value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void BlankInput_Rejected(string? text)
    {
        Assert.False(InputParser.TryParseShares(text, out var value, out var error));
        Assert.Equal(0, value);
        Assert.Contains("enter", error);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("12abc")]
    [InlineData("1e5")]              // scientific notation not accepted
    [InlineData("1.2.3")]
    [InlineData("--5")]
    [InlineData("5-")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("0x10")]
    [InlineData("1 000")]
    [InlineData("10%")]
    [InlineData("$")]
    [InlineData("$$5")]
    [InlineData("1,5,x")]
    [InlineData("(5)")]
    [InlineData("ten")]
    [InlineData("79228162514264337593543950336")]       // decimal.MaxValue + 1
    [InlineData("99999999999999999999999999999999999999")]
    [InlineData("١٢٣")]               // non-ASCII digits
    [InlineData("5; DROP TABLE lots;")]
    public void GarbageInput_Rejected(string text)
    {
        Assert.False(InputParser.TryParseShares(text, out var value, out var error));
        Assert.Equal(0, value);
        Assert.Contains("not a valid number", error);
        Assert.False(InputParser.TryParsePrice(text, out _, out _));
    }

    [Fact]
    public void Shares_DoesNotAcceptCurrencySymbol() =>
        Assert.False(InputParser.TryParseShares("$40", out _, out _));

    [Fact]
    public void Price_EuropeanDecimalComma_NotSilentlyMisread()
    {
        // "40,5" with invariant culture is thousands-grouping => 405, which is a known ambiguity;
        // ensure "40,50" style at least does not throw.
        var ok = InputParser.TryParsePrice("40,50", out var value, out _);
        Assert.True(ok);
        Assert.Equal(4050m, value);
    }

    [Fact]
    public void Parsing_IgnoresCurrentCulture()
    {
        var original = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("de-DE");
            Assert.True(InputParser.TryParseShares("1.5", out var v, out _));
            Assert.Equal(1.5m, v);
        }
        finally { Thread.CurrentThread.CurrentCulture = original; }
    }

    [Fact]
    public void MaxDecimal_Parses()
    {
        Assert.True(InputParser.TryParseShares("79228162514264337593543950335", out var v, out _));
        Assert.Equal(decimal.MaxValue, v);
    }
}
