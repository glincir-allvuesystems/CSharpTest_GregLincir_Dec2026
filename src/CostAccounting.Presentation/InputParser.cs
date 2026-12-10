using System.Globalization;

namespace CostAccounting.Presentation;

/// <summary>
/// Converts raw user text into numbers. Only checks *format*; business rules
/// (positive shares, enough shares, etc.) live in the business layer.
/// </summary>
public static class InputParser
{
    private const NumberStyles Styles =
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite |
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands;

    public static bool TryParseShares(string? text, out decimal value, out string error) =>
        TryParse(text, allowCurrencySymbol: false, "shares", out value, out error);

    public static bool TryParsePrice(string? text, out decimal value, out string error) =>
        TryParse(text, allowCurrencySymbol: true, "price", out value, out error);

    private static bool TryParse(string? text, bool allowCurrencySymbol, string label, out decimal value, out string error)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(text))
        {
            error = $"Please enter the {label}.";
            return false;
        }

        var s = text.Trim();
        if (allowCurrencySymbol && s.StartsWith('$'))
            s = s[1..].TrimStart();

        // Invariant culture: '.' decimal separator, ',' thousands, regardless of machine locale.
        if (!decimal.TryParse(s, Styles, CultureInfo.InvariantCulture, out value))
        {
            value = 0;
            error = $"'{text.Trim()}' is not a valid number for {label}.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
