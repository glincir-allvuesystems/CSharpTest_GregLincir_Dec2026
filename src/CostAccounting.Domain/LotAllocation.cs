namespace CostAccounting.Domain;

/// <summary>The portion of a lot that a sale consumed.</summary>
public sealed record LotAllocation
{
    public LotAllocation(PurchaseLot lot, decimal shares)
    {
        ArgumentNullException.ThrowIfNull(lot);
        if (shares <= 0 || shares > lot.Shares)
            throw new ArgumentOutOfRangeException(nameof(shares), shares, "Allocated shares must be > 0 and <= lot shares.");

        Lot = lot;
        Shares = shares;
    }

    public PurchaseLot Lot { get; }
    public decimal Shares { get; }
    public decimal Cost => Shares * Lot.PricePerShare;
}
