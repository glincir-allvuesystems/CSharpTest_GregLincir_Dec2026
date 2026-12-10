using CostAccounting.Business;

namespace CostAccounting.Presentation;

/// <summary>
/// Interactive loop. Depends only on business-layer abstractions and injected
/// reader/writer, so it is fully testable without a real console.
/// </summary>
public sealed class ConsoleApp
{
    private static readonly string[] QuitWords = { "q", "quit", "exit" };

    private readonly ISaleCalculationService _sales;
    private readonly ILotService _lots;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleApp(ISaleCalculationService sales, ILotService lots, TextReader input, TextWriter output)
    {
        _sales = sales ?? throw new ArgumentNullException(nameof(sales));
        _lots = lots ?? throw new ArgumentNullException(nameof(lots));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void Run()
    {
        _output.WriteLine("Cost Accounting - FIFO sale calculator");
        _output.WriteLine("Type 'q' at any prompt to quit.");
        _output.WriteLine();

        while (true)
        {
            _output.WriteLine(ResultFormatter.FormatLots(_lots.GetLots()));
            _output.WriteLine();

            if (!Prompt("Shares to sell: ", InputParser.TryParseShares, out var shares)) return;
            if (!Prompt("Sale price per share: ", InputParser.TryParsePrice, out var price)) return;

            try
            {
                var result = _sales.Calculate(new SaleRequest(shares, price));
                _output.WriteLine();
                _output.WriteLine(ResultFormatter.FormatResult(result));
            }
            catch (SaleCalculationException ex)
            {
                _output.WriteLine($"Error: {ex.Message}");
            }

            _output.WriteLine();
        }
    }

    private delegate bool TryParse(string? text, out decimal value, out string error);

    /// <summary>Re-prompts until the text parses. Returns false on quit or end of input.</summary>
    private bool Prompt(string prompt, TryParse tryParse, out decimal value)
    {
        value = 0;
        while (true)
        {
            _output.Write(prompt);
            var line = _input.ReadLine();

            if (line is null) // EOF (Ctrl+Z / piped input exhausted)
                return false;
            if (QuitWords.Contains(line.Trim(), StringComparer.OrdinalIgnoreCase))
                return false;

            if (tryParse(line, out value, out var error))
                return true;

            _output.WriteLine($"Error: {error}");
        }
    }
}
