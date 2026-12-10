using CostAccounting.Domain;

namespace CostAccounting.Data;

public interface ILotRepository
{
    /// <summary>Returns a snapshot of all lots in insertion order.</summary>
    IReadOnlyList<PurchaseLot> GetAll();

    void Add(PurchaseLot lot);
}
