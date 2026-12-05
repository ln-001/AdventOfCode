namespace AdventOfCode;

public static class Day2
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: " + ReadProgram("Input/input2.txt", null));
        Console.WriteLine("Part 2: " + ReadProgramLongest("Input/input3.txt", null));
    }

    private static int ReadProgram(string? filePath, string? iprogram)
    {
        var program = filePath != null ? string.Concat(File.ReadLines(filePath)) : iprogram;
        var totalSteps = 0;
        var position = 0;
        var sequence = string.Concat(Enumerable.Repeat("roygbv", program!.Length * 2));

        foreach (var volgendeChar in program)
        {
            var index = sequence.IndexOf(volgendeChar, position + 1);
            totalSteps += index - position;
            position = index;
        }
        return totalSteps;
    }

    private static int ReadProgramLongest(string? filePath, string? iprogram)
    {
        var program = filePath != null ? string.Concat(File.ReadLines(filePath)) : iprogram;
        var smallSequence = "roygbv";

        var counts = new Dictionary<char, int>();
        foreach (var c in smallSequence)
            counts[c] = program!.Count(c.Equals);

        var totalSteps = 0;
        var position = 0;

        for (var move = 0; move < program!.Length; move++)
        {
            var bestDistance = -1;
            var bestChar = '?';

            foreach (var c in smallSequence)
            {
                if (counts[c] == 0)
                    continue;

                var d = (smallSequence.IndexOf(c) - position % 6 + 6) % 6;
                if (d == 0) d = 6;

                if (d > bestDistance)
                {
                    bestDistance = d;
                    bestChar = c;
                }
            }

            totalSteps += bestDistance;
            position += bestDistance;
            counts[bestChar]--;
        }

        return totalSteps;
    }
}