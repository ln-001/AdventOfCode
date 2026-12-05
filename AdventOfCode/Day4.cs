namespace AdventOfCode;

public static class Day4
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: " + BarCodes("Input/input6.txt"));
        Console.WriteLine("Part 2: " + BarCode("Input/input6.txt"));
    }

    private static int BarCodes(string filePath)
    {
        var codes = File.ReadAllLines(filePath)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToArray();

        var numberOfOperations = 0;

        foreach (var barcode in codes)
        {
            var n = barcode.Length;
            var stampSize = 0;

            if (barcode.Distinct().Count() == 1 || (barcode.Distinct().Count() == 2 && barcode.Contains('?')))
            {
                numberOfOperations += 1;
            }
            else
            {
                for (var i = 1; i <= n; i++)
                {
                    var stamp = new char[i];
                    Array.Fill(stamp, '?');
                    var matches = true;

                    for (var c = 0; c < n; c++)
                    {
                        if (barcode[c] == '?')
                            continue;
                        var positionsToCheck = c % i;

                        if (stamp[positionsToCheck] == '?')
                            stamp[positionsToCheck] = barcode[c];

                        else if (stamp[positionsToCheck] != barcode[c])
                            matches = false;

                    }
                    stampSize = stamp.Length;
                    if (matches)
                        break;
                }
                numberOfOperations += stampSize;

            }
        }

        return numberOfOperations;
    }

    private static int BarCode(string filePath)
    {
        var barcode = string.Concat(File.ReadAllLines(filePath));

        var numberOfOperations = 0;

        var n = barcode.Length;
        var stampSize = 0;

        if (barcode.Distinct().Count() == 1 || (barcode.Distinct().Count() == 2 && barcode.Contains('?')))
        {
            numberOfOperations += 1;
        }
        else
        {
            for (var i = 1; i <= n; i++)
            {
                var stamp = new char[i];
                Array.Fill(stamp, '?');
                var matches = true;

                for (var c = 0; c < n; c++)
                {
                    if (barcode[c] == '?')
                        continue;
                    var positionsToCheck = c % i;

                    if (stamp[positionsToCheck] == '?')
                        stamp[positionsToCheck] = barcode[c];

                    else if (stamp[positionsToCheck] != barcode[c])
                        matches = false;

                }
                stampSize = stamp.Length;
                if (matches)
                    break;
            }
            numberOfOperations += stampSize;

        }

        return numberOfOperations;
    }
}