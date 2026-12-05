namespace AdventOfCode;

public static class Day1
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: " +  ReadMostFrequentNumbers("Input/input.txt"));
        Console.WriteLine("Part 2: " + ReadLeastFrequentNumbers("Input/input.txt"));
    }

    private static int ReadMostFrequentNumbers(string filePath) =>
        File.ReadLines(filePath)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Select(int.Parse)
            .GroupBy(n => n)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => acc * g.Key);

    private static int ReadLeastFrequentNumbers(string filePath) =>
        File.ReadLines(filePath)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Select(int.Parse)
            .GroupBy(n => n)
            .OrderBy(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => acc * g.Key);
}