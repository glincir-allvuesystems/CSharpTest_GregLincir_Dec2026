using CostAccounting.Domain;

namespace CostAccounting.Business;

/// <summary>Lot access for the presentation layer, so it never touches the data layer directly.</summary>
public interface ILotService
{
    /// <summary>All lots ordered by purchase date (insertion order breaks ties).</summary>
    IReadOnlyList<PurchaseLot> GetLots();

    /// <exception cref="SaleCalculationException">Invalid lot values.</exception>
    PurchaseLot AddLot(DateOnly purchaseDate, decimal shares, decimal pricePerShare);
}
