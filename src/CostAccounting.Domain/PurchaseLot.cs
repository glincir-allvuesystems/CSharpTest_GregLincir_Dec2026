namespace CostAccounting.Domain;

/// <summary>
/// A single purchase of shares (a "lot"). Immutable; selling never mutates a lot.
/// </summary>
public sealed record PurchaseLot
{
    public PurchaseLot(DateOnly purchaseDate, decimal shares, decimal pricePerShare)
    {
        if (shares <= 0)
            throw new ArgumentOutOfRangeException(nameof(shares), shares, "Lot shares must be greater than zero.");
        if (pricePerShare < 0)
            throw new ArgumentOutOfRangeException(nameof(pricePerShare), pricePerShare, "Lot price cannot be negative.");

        PurchaseDate = purchaseDate;
        Shares = shares;
        PricePerShare = pricePerShare;
    }

    public DateOnly PurchaseDate { get; }
    public decimal Shares { get; }
    public decimal PricePerShare { get; }
    public decimal TotalCost => Shares * PricePerShare;
}
