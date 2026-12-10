using CostAccounting.Domain;

namespace CostAccounting.Data;

/// <summary>Thread-safe in-memory store. Stand-in for a database-backed repository.</summary>
public sealed class InMemoryLotRepository : ILotRepository
{
    private readonly object _gate = new();
    private readonly List<PurchaseLot> _lots = new();

    public InMemoryLotRepository() { }

    public InMemoryLotRepository(IEnumerable<PurchaseLot> seed)
    {
        ArgumentNullException.ThrowIfNull(seed);
        foreach (var lot in seed)
            Add(lot);
    }

    public IReadOnlyList<PurchaseLot> GetAll()
    {
        lock (_gate)
            return _lots.ToArray();
    }

    public void Add(PurchaseLot lot)
    {
        ArgumentNullException.ThrowIfNull(lot);
        lock (_gate)
            _lots.Add(lot);
    }
}
