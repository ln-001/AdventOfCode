using System.Text;

namespace AdventOfCode;

public static class Day6
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: " + Lights("Input/input8.txt"));
        var result = LightsCoordinates("Input/input8.txt");
        Console.WriteLine($"Part 2: {result}");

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
    
    private static (int, int) LightsCoordinates(string filepath)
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

        var corners = connections.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();

        /*
         * I'm feeling stupid so commenting this one so I will remember what happened.
         * We choose two adjacent corners and we calculate the distance between them
         */
        var cornerA = corners[0];
        var distancesCornerA = Search(connections, cornerA);
        var cornerB = corners.Where(k => k != cornerA)
            .OrderBy(k => distancesCornerA[k])
            .First();
        var distancesCornerB = Search(connections, cornerB);

        var distanceBetweenTheCorners = distancesCornerA[cornerB];

        // We convert the distance to coordinates
        (int r, int c) RowCol(int light)
        {
            var c = (distancesCornerA[light] - distancesCornerB[light] + distanceBetweenTheCorners) / 2;
            var r = distancesCornerA[light] - c;
            return (r, c);
        }

        // We calculate the coordinates of each light (the anchors + the target)
        var rc1 = RowCol(1);
        var rc2 = RowCol(2);
        var rc3 = RowCol(3);
        var rcTarget = RowCol(2026);
        
        /*
         * Because the above coordinates are relative to the chosen corners we need to move these to the coordinates
         * provided. Since we don't know if the provided coordinates have other directions than the ones we got wee need
         * to evaluate for possible rotations or mirroring.
         */

        (int x, int y) t1 = (47, 30), t2 = (29, 59), t3 = (56, 35);

        foreach (var swap in new[] { false, true })
        foreach (var sx in new[] { 1, -1 })
        foreach (var sy in new[] { 1, -1 })
        {
            var raw1 = Transform(rc1.r, rc1.c, swap, sx, sy, 0, 0);
            var ox = t1.x - raw1.x;
            var oy = t1.y - raw1.y;

            if (Transform(rc2.r, rc2.c, swap, sx, sy, ox, oy) == t2 &&
                Transform(rc3.r, rc3.c, swap, sx, sy, ox, oy) == t3)
            {
                return Transform(rcTarget.r, rcTarget.c, swap, sx, sy, ox, oy);
            }
        }

        throw new Exception("No orientation matched");
    }
    
    
    private static (int x, int y) Transform(int r, int c, bool swap, int sx, int sy, int ox, int oy)
    {
        var x = sx * (swap ? c : r) + ox;
        var y = sy * (swap ? r : c) + oy;
        return (x, y);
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



