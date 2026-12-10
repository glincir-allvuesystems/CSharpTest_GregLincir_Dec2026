using CostAccounting.Data;
using CostAccounting.Domain;

namespace CostAccounting.Business;

public sealed class SaleCalculationService : ISaleCalculationService
{
    private readonly ILotRepository _repository;
    private readonly IReadOnlyDictionary<CostingMethod, ICostingStrategy> _strategies;

    public SaleCalculationService(ILotRepository repository, IEnumerable<ICostingStrategy> strategies)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(strategies);

        _repository = repository;
        _strategies = strategies.ToDictionary(s => s.Method);
    }

    public SaleResult Calculate(SaleRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        Validate(request);

        if (!_strategies.TryGetValue(request.Method, out var strategy))
            throw new SaleCalculationException($"Costing method '{request.Method}' is not supported.");

        var lots = _repository.GetAll();

        try
        {
            var available = lots.Sum(l => l.Shares);
            if (request.Shares > available)
                throw new InsufficientSharesException(request.Shares, available);

            var allocations = strategy.Allocate(lots, request.Shares);

            var costSold = allocations.Sum(a => a.Cost);
            var costRemaining = lots.Sum(l => l.TotalCost) - costSold;
            var remainingShares = available - request.Shares;

            return new SaleResult(
                SharesSold: request.Shares,
                SalePricePerShare: request.PricePerShare,
                RemainingShares: remainingShares,
                CostBasisPerShareSold: costSold / request.Shares,
                CostBasisPerShareRemaining: remainingShares > 0 ? costRemaining / remainingShares : null,
                TotalProceeds: request.Shares * request.PricePerShare,
                TotalCostBasis: costSold,
                Allocations: allocations);
        }
        catch (OverflowException ex)
        {
            throw new SaleCalculationException("The shares and/or price are too large to calculate.", ex);
        }
    }

    private static void Validate(SaleRequest request)
    {
        if (request.Shares <= 0)
            throw new SaleCalculationException("Shares to sell must be greater than zero.");
        if (request.PricePerShare < 0)
            throw new SaleCalculationException("Price per share cannot be negative.");
        if (!Enum.IsDefined(request.Method))
            throw new SaleCalculationException($"Costing method '{request.Method}' is not supported.");
    }
}
