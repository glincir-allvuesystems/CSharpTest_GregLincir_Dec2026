namespace CostAccounting.Domain;

/// <summary>
/// Outcome of a (hypothetical) sale. Values are full precision; rounding is a presentation concern.
/// </summary>
/// <param name="SharesSold">Number of shares sold.</param>
/// <param name="SalePricePerShare">Sale price per share.</param>
/// <param name="RemainingShares">Shares still held after the sale.</param>
/// <param name="CostBasisPerShareSold">Weighted-average cost per sold share.</param>
/// <param name="CostBasisPerShareRemaining">Average cost per remaining share; null when nothing remains.</param>
/// <param name="TotalProceeds">Shares sold * sale price.</param>
/// <param name="TotalCostBasis">Cost of the sold shares.</param>
/// <param name="Allocations">Which lots were consumed, in consumption order.</param>
public sealed record SaleResult(
    decimal SharesSold,
    decimal SalePricePerShare,
    decimal RemainingShares,
    decimal CostBasisPerShareSold,
    decimal? CostBasisPerShareRemaining,
    decimal TotalProceeds,
    decimal TotalCostBasis,
    IReadOnlyList<LotAllocation> Allocations)
{
    /// <summary>Profit (positive) or loss (negative).</summary>
    public decimal TotalProfit => TotalProceeds - TotalCostBasis;
}
