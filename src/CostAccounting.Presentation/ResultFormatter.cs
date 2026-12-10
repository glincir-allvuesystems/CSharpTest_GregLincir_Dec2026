using System.Globalization;
using System.Text;
using CostAccounting.Domain;

namespace CostAccounting.Presentation;

/// <summary>Renders domain objects as text. Rounding to cents happens here only.</summary>
public static class ResultFormatter
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public static string FormatMoney(decimal amount)
    {
        var rounded = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (rounded == 0) rounded = 0m; // never print "-$0.00"
        return rounded < 0
            ? "-$" + (-rounded).ToString("#,##0.00", Culture)
            : "$" + rounded.ToString("#,##0.00", Culture);
    }

    public static string FormatShares(decimal shares) => shares.ToString("#,##0.####", Culture);

    public static string FormatLots(IReadOnlyList<PurchaseLot> lots)
    {
        if (lots.Count == 0)
            return "No lots available.";

        var sb = new StringBuilder();
        sb.AppendLine("Purchase lots:");
        foreach (var lot in lots)
            sb.AppendLine($"  {lot.PurchaseDate:yyyy-MM-dd}  {FormatShares(lot.Shares),10} shares @ {FormatMoney(lot.PricePerShare)}");
        return sb.ToString().TrimEnd();
    }

    public static string FormatResult(SaleResult r)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Sale: {FormatShares(r.SharesSold)} shares @ {FormatMoney(r.SalePricePerShare)}");
        foreach (var a in r.Allocations)
            sb.AppendLine($"  from {a.Lot.PurchaseDate:yyyy-MM-dd} lot: {FormatShares(a.Shares)} @ {FormatMoney(a.Lot.PricePerShare)}");
        sb.AppendLine($"1. Remaining shares:                  {FormatShares(r.RemainingShares)}");
        sb.AppendLine($"2. Cost basis/share (sold):           {FormatMoney(r.CostBasisPerShareSold)}");
        sb.AppendLine($"3. Cost basis/share (remaining):      {(r.CostBasisPerShareRemaining is { } c ? FormatMoney(c) : "N/A (no shares remain)")}");
        var label = r.TotalProfit < 0 ? "loss" : "profit";
        sb.Append($"4. Total {label}:                    {FormatMoney(r.TotalProfit)}");
        return sb.ToString();
    }
}
