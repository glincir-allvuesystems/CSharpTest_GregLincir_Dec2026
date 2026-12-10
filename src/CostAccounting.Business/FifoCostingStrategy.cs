using CostAccounting.Domain;

namespace CostAccounting.Business;

/// <summary>Sells from the oldest lot first. Ties on date keep insertion order (stable sort).</summary>
public sealed class FifoCostingStrategy : ICostingStrategy
{
    public CostingMethod Method => CostingMethod.Fifo;

    public IReadOnlyList<LotAllocation> Allocate(IReadOnlyList<PurchaseLot> lots, decimal sharesToSell)
    {
        ArgumentNullException.ThrowIfNull(lots);
        if (sharesToSell <= 0)
            throw new ArgumentOutOfRangeException(nameof(sharesToSell), sharesToSell, "Shares to sell must be greater than zero.");

        var allocations = new List<LotAllocation>();
        var remaining = sharesToSell;

        foreach (var lot in lots.OrderBy(l => l.PurchaseDate)) // LINQ OrderBy is stable
        {
            if (remaining == 0)
                break;

            var take = Math.Min(lot.Shares, remaining);
            allocations.Add(new LotAllocation(lot, take));
            remaining -= take;
        }

        if (remaining > 0)
            throw new InsufficientSharesException(sharesToSell, lots.Sum(l => l.Shares));

        return allocations;
    }
}
