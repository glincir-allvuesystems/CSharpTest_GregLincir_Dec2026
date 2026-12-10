namespace CostAccounting.Business;

/// <summary>A sale request is invalid or cannot be calculated. Message is safe to show to users.</summary>
public class SaleCalculationException : Exception
{
    public SaleCalculationException(string message) : base(message) { }
    public SaleCalculationException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>The sale asks for more shares than are held.</summary>
public sealed class InsufficientSharesException : SaleCalculationException
{
    public InsufficientSharesException(decimal requested, decimal available)
        : base($"Cannot sell {requested:0.####} shares; only {available:0.####} available.")
    {
        Requested = requested;
        Available = available;
    }

    public decimal Requested { get; }
    public decimal Available { get; }
}
