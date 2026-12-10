using CostAccounting.Domain;

namespace CostAccounting.Business;

public interface ISaleCalculationService
{
    /// <summary>Calculates a hypothetical sale against current lots. Does not modify the lots.</summary>
    /// <exception cref="SaleCalculationException">Invalid request or not enough shares.</exception>
    SaleResult Calculate(SaleRequest request);
}
