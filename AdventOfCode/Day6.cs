using System.Text;

namespace AdventOfCode;

public static class Day6
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: " + Lights("Input/input8.txt"));
    }

    private static int Lights(string filepath)
    {
        var input = File.ReadAllLines(filepath);
        var connections = new Dictionary<int, HashSet<int>>();
        
        foreach (var line in input)
        {
            var firstSegment = line.Split('-');
            var value = int.Parse(firstSegment[0]);
            foreach (var part in firstSegment[1].Split(','))
                AddEdge(value, int.Parse(part), connections);
        }
        
        
        var distancesFromCorner1 = new Dictionary<int,int>();
        var distancesFromCorner2 = new Dictionary<int, int>();
        var distancesFromCorner3 = new Dictionary<int, int>();
        var distancesFromCorner4 = new Dictionary<int, int>();
        
        var corners = connections.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();
        
        distancesFromCorner1 = Search(connections, corners[0]);
        distancesFromCorner2 = Search(connections, corners[1]);
        distancesFromCorner3 = Search(connections, corners[2]);
        distancesFromCorner4 = Search(connections, corners[3]);
        
        var maps = new[] { distancesFromCorner1, distancesFromCorner2, distancesFromCorner3, distancesFromCorner4 };

        
        var common = connections.Keys.First(node => maps.Select(m => m[node]).Distinct().Count() == 1);

        return common;

    }
    
    private static void AddEdge(int a, int b, Dictionary<int, HashSet<int>> connections)
    {
        if (!connections.TryGetValue(a, out var setA))
            connections[a] = setA = [];
        setA.Add(b);

        if (!connections.TryGetValue(b, out var setB))
            connections[b] = setB = [];
        setB.Add(a);
    }

    private static Dictionary<int, int> Search(Dictionary<int, HashSet<int>> connections, int root)
    {
        var distances = new Dictionary<int, int>{[root] = 0
    };

    Queue<int> queue = new Queue<int>();
        List<int> explored = new List<int>();
        queue.Enqueue(root);
        
        while (queue.Any())
        {
            var node = queue.Dequeue();
            foreach (var neighbour in connections[node])
            {
                if (distances.ContainsKey(neighbour)) continue;
                distances[neighbour] = distances[node] + 1;
                queue.Enqueue(neighbour);
            }
        }
        return distances;
    }
}



