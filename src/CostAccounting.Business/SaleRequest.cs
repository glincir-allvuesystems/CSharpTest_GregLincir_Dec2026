using CostAccounting.Domain;

namespace CostAccounting.Business;

public sealed record SaleRequest(decimal Shares, decimal PricePerShare, CostingMethod Method = CostingMethod.Fifo);
