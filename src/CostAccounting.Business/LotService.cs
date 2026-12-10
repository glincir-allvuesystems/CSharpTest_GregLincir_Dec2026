using CostAccounting.Data;
using CostAccounting.Domain;

namespace CostAccounting.Business;

public sealed class LotService : ILotService
{
    private readonly ILotRepository _repository;

    public LotService(ILotRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public IReadOnlyList<PurchaseLot> GetLots() =>
        _repository.GetAll().OrderBy(l => l.PurchaseDate).ToArray();

    public PurchaseLot AddLot(DateOnly purchaseDate, decimal shares, decimal pricePerShare)
    {
        if (shares <= 0)
            throw new SaleCalculationException("Lot shares must be greater than zero.");
        if (pricePerShare < 0)
            throw new SaleCalculationException("Lot price cannot be negative.");

        var lot = new PurchaseLot(purchaseDate, shares, pricePerShare);
        _repository.Add(lot);
        return lot;
    }
}
