namespace AdventOfCode;

public static class Day3
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: " + CountTrees("Input/input4.txt"));
        Console.WriteLine("Part 2: " + CountSquares("Input/input5.txt"));
    }

    private static int CountTrees(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToArray();

        int rows = lines.Length;
        int cols = lines[0].Length;

        char[,] grid = new char[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c] = lines[r][c];
            }
        }

        int count = 0;

        for (int r1 = 0; r1 < rows; r1++)
        {
            for (int r2 = r1 + 1; r2 < rows; r2++)
            {
                int d = r2 - r1;
                for (int c = 0; c + d < cols; c++)
                {
                    if (grid[r1, c] == '#' && grid[r1, c + d] == '#'
                                           && grid[r2, c] == '#' && grid[r2, c + d] == '#')
                        count++;
                }
            }
        }
        return count;
    }

    private static int CountSquares(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToArray();

        int rows = lines.Length;
        int cols = lines[0].Length;

        char[,] grid = new char[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c] = lines[r][c];
            }
        }

        var points = new List<(int r, int c)>();
        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            if (grid[r, c] == '#')
                points.Add((r, c));

        var set = points.ToHashSet();

        int count = 0;
        int n = points.Count;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i == j) continue;

                int ar = points[i].r, ac = points[i].c;
                int dr = points[j].r - ar, dc = points[j].c - ac;

                (int, int) c1 = (points[j].r - dc, points[j].c + dr);
                (int, int) c2 = (ar - dc, ac + dr);

                if (set.Contains(c1) && set.Contains(c2))
                    count++;
            }
        }

        return count / 4;
    }
}