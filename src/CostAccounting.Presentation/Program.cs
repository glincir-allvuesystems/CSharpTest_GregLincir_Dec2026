using CostAccounting.Business;
using CostAccounting.Presentation;
using CostAccounting.Data;

// Composition root: the only place concrete layers are wired together.
var repository = new InMemoryLotRepository(SeedData.CreateDefaultLots());
var strategies = new ICostingStrategy[] { new FifoCostingStrategy() };

var app = new ConsoleApp(
    new SaleCalculationService(repository, strategies),
    new LotService(repository),
    System.Console.In,
    System.Console.Out);

app.Run();
