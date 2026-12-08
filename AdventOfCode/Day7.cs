using System.Text.RegularExpressions;

namespace AdventOfCode;

public class Day7
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: Shovel ->" + Shovel("Input/input9.txt"));
    }

    private static (int x, int y) Shovel(string filename)
{
    var instructions = File.ReadAllLines(filename);
    var unresolved = new List<string>();

    var definitions = new Dictionary<string, List<string>>();
    foreach (var line in instructions)
    {
        var name = line.Split(' ')[0];
        if (!definitions.TryGetValue(name, out var list))
            definitions[name] = list = new List<string>();
        list.Add(line);
    }

    var memo = new Dictionary<string, (int x, int y)?>();

    (int x, int y)? Resolve(string name)
    {
        if (memo.TryGetValue(name, out var cached)) return cached;

        (int x, int y)? result = null;

        if (definitions.TryGetValue(name, out var defs))
        {
            foreach (var line in defs)
            {
                (int x, int y)? candidate = null;

                var at = Regex.Match(line, @"is at (-?\d+),(-?\d+)");
                var from = Regex.Match(line, @"is ([+-]?\d+),([+-]?\d+) from (\w+)");
                var between = Regex.Match(line, @"is between (\w+) and (\w+)");

                if (at.Success)
                {
                    candidate = (int.Parse(at.Groups[1].Value), int.Parse(at.Groups[2].Value));
                }
                else if (from.Success)
                {
                    var parent = Resolve(from.Groups[3].Value);
                    if (parent is (int px, int py))
                        candidate = (px + int.Parse(from.Groups[1].Value),
                                    py + int.Parse(from.Groups[2].Value));
                }
                else if (between.Success)
                {
                    var a = Resolve(between.Groups[1].Value);
                    var b = Resolve(between.Groups[2].Value);
                    if (a is (int ax, int ay) && b is (int bx, int by))
                        candidate = ((ax + bx) / 2, (ay + by) / 2);
                }

                if (candidate is not null && result is null)
                    result = candidate;
            }
        }

        memo[name] = result;
        if (result is null) unresolved.Add(name);
        return result;
    }
    
    return Resolve("SHOVEL").Value;
    }
}