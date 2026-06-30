using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class DijkstraService
{
    public RouteResult FindShortestPath(CityGraph graph, string origin, string destination)
    {
        var distances = graph.GetVertices().ToDictionary(vertex => vertex, _ => int.MaxValue, StringComparer.Ordinal);
        var previous = new Dictionary<string, string>(StringComparer.Ordinal);
        var queue = new PriorityQueue<string, int>();

        if (!distances.ContainsKey(origin) || !distances.ContainsKey(destination))
        {
            return new RouteResult([], int.MaxValue);
        }

        distances[origin] = 0;
        queue.Enqueue(origin, 0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == destination)
            {
                break;
            }

            foreach (var edge in graph.GetNeighbors(current))
            {
                if (distances[current] == int.MaxValue)
                {
                    continue;
                }

                var newDistance = distances[current] + edge.Cost;

                if (newDistance >= distances[edge.To])
                {
                    continue;
                }

                distances[edge.To] = newDistance;
                previous[edge.To] = current;
                queue.Enqueue(edge.To, newDistance);
            }
        }

        if (distances[destination] == int.MaxValue)
        {
            return new RouteResult([], int.MaxValue);
        }

        var path = new List<string>();
        for (var current = destination; current is not null; current = previous.GetValueOrDefault(current))
        {
            path.Add(current);

            if (current == origin)
            {
                break;
            }
        }

        path.Reverse();

        return new RouteResult(path, distances[destination]);
    }
}
