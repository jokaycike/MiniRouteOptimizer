using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class CityGraph
{
    private readonly Dictionary<string, List<Edge>> adjacencyList = new(StringComparer.Ordinal);

    public void AddConnection(string from, string to, int cost)
    {
        if (cost < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cost), "O custo da conexão não pode ser negativo.");
        }

        if (!adjacencyList.ContainsKey(from))
        {
            adjacencyList[from] = [];
        }

        if (!adjacencyList.ContainsKey(to))
        {
            adjacencyList[to] = [];
        }

        adjacencyList[from].Add(new Edge(from, to, cost));
    }

    public IReadOnlyCollection<string> GetVertices()
    {
        return adjacencyList.Keys.ToList();
    }

    public IReadOnlyCollection<Edge> GetEdges()
    {
        return adjacencyList.Values.SelectMany(edges => edges).ToList();
    }

    public IReadOnlyCollection<Edge> GetNeighbors(string vertex)
    {
        return adjacencyList.TryGetValue(vertex, out var neighbors)
            ? neighbors.ToList()
            : [];
    }
}
