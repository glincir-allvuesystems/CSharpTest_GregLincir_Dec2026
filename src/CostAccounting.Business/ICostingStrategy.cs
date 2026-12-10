using CostAccounting.Domain;

namespace CostAccounting.Business;

/// <summary>Decides which lots a sale consumes. One implementation per <see cref="CostingMethod"/>.</summary>
public interface ICostingStrategy
{
    CostingMethod Method { get; }

    /// <summary>
    /// Allocates <paramref name="sharesToSell"/> across <paramref name="lots"/>.
    /// Must not mutate the lots. Throws <see cref="InsufficientSharesException"/> if lots can't cover the sale.
    /// </summary>
    IReadOnlyList<LotAllocation> Allocate(IReadOnlyList<PurchaseLot> lots, decimal sharesToSell);
}
