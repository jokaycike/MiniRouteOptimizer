using MiniRouteOptimizer.Services;

Console.WriteLine("MiniRouteOptimizer");
Console.WriteLine("Execute os testes com: dotnet test");

var graph = SampleGraphFactory.Create();
var dijkstra = new DijkstraService();
var sorter = new RouteSorter();

var route = dijkstra.FindShortestPath(graph, "Centro", "Cliente");
Console.WriteLine($"Menor caminho: {string.Join(" -> ", route.Path)}");
Console.WriteLine($"Custo total: {route.TotalCost}");

var ordered = sorter.SortByCostThenStops(new[] { route }).ToList();
Console.WriteLine($"Rotas ordenadas: {ordered.Count}");
