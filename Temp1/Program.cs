using System;
using System.Collections.Generic;
using System.Text;

namespace Temp1
{
    public class Program
    {
        static Dictionary<int, int> Dijkstra(
            Dictionary<int, Dictionary<int, int>> graph,
            int start)
        {
            var distances = new Dictionary<int, int>();
            var visited = new HashSet<int>();

            foreach (var vertex in graph.Keys)
                distances[vertex] = int.MaxValue;

            distances[start] = 0;

            while (visited.Count < graph.Count)
            {
                int minVertex = -1;
                int minDistance = int.MaxValue;

                foreach (var v in distances)
                {
                    if (!visited.Contains(v.Key) && v.Value < minDistance)
                    {
                        minDistance = v.Value;
                        minVertex = v.Key;
                    }
                }

                if (minVertex == -1)
                    break;

                visited.Add(minVertex);

                foreach (var neighbor in graph[minVertex])
                {
                    int newDist = distances[minVertex] + neighbor.Value;

                    if (newDist < distances[neighbor.Key])
                        distances[neighbor.Key] = newDist;
                }
            }

            return distances;
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            var graph = new Dictionary<int, Dictionary<int, int>>
            {
                { 0, new Dictionary<int, int> { {1,5}, {2,8}, {5,2} } },
                { 1, new Dictionary<int, int> { {0,5}, {4,3}, {2,5} } },
                { 2, new Dictionary<int, int> { {0,8}, {1,5}, {3,2} } },
                { 3, new Dictionary<int, int> { {2,2}, {4,3} } },
                { 4, new Dictionary<int, int> { {1,3}, {3,3}, {5,4} } },
                { 5, new Dictionary<int, int> { {0,2}, {4,4} } }
            };

            var result = Dijkstra(graph, 0);

            Console.WriteLine("Мінімальна відстань до вершин:");
            foreach (var v in result)
                Console.WriteLine($"Вершина {v.Key} → {v.Value}");
        }
    }
}
