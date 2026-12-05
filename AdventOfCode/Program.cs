using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;


// Day 1

// Puzzle 1: 
static int ReadMostFrequentNumbers(string filePath) =>
    File.ReadLines(filePath)
        .Select(line => line.Trim())
        .Where(line => line.Length > 0)
        .Select(int.Parse)
        .GroupBy(n => n)
        .OrderByDescending(g => g.Count())
        .Take(3)
        .Aggregate(1, (acc, g) => acc * g.Key);


// Puzzle 2:
static int ReadLeastFrequentNumbers(string filePath) =>
    File.ReadLines(filePath)
        .Select(line => line.Trim())
        .Where(line => line.Length > 0)
        .Select(int.Parse)
        .GroupBy(n => n)
        .OrderBy(g => g.Count())
        .Take(3)
        .Aggregate(1, (acc, g) => acc * g.Key);

// Answer 1:
Console.WriteLine(ReadMostFrequentNumbers("input.txt"));

// Answer 2:
Console.WriteLine(ReadLeastFrequentNumbers("input.txt"));

// Day 2

// Part 1
static int ReadProgram(string? filePath, string? iprogram)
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

Console.WriteLine(ReadProgram("input2.txt", null));

// Part 2
static int ReadProgramLongest(string? filePath, string? iprogram)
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
Console.WriteLine(ReadProgramLongest("input3.txt", null));

// Day 3

// Part 1

static int CountTrees(string filePath)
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

Console.WriteLine(CountTrees("input4.txt"));

// Part 2 

static int CountSquares(string filePath)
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

Console.WriteLine(CountSquares("input5.txt"));



// Day 4 

// Part 1

static int BarCodes(string filePath)
{
    var codes = File.ReadAllLines(filePath)
        .Where(l => !string.IsNullOrWhiteSpace(l))
        .ToArray();
    
    var numberOfOperations = 0;

    foreach (var barcode in codes)
    { 
        var n =  barcode.Length;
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

Console.WriteLine(BarCodes("input6.txt"));

// Part 2
static int BarCode(string filePath)
{
    var barcode = string.Concat(File.ReadAllLines(filePath));
    
    var numberOfOperations = 0;
    
        var n =  barcode.Length;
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

Console.WriteLine(BarCode("input6.txt"));


// Day 5

// Part 1

static int Microwave(string filepath)
{
    var buttons = string.Concat(File.ReadAllLines(filepath)).Split(' ');
    var numbers = new HashSet<int>();
    
    foreach (var button in buttons)
    {
        numbers.Add(Calculate(0, button));
    }

    foreach (var buttonx in buttons)
    {
        foreach (var buttony in buttons)
        {
            var value1 = Calculate(0, buttonx);
            numbers.Add(Calculate(value1, buttony));
        }
    }
    
    foreach (var buttonX in buttons)
    {
        foreach (var buttonY in buttons)
        {
            foreach (var buttonZ in buttons)
            {
                var value1 = Calculate(0, buttonX);
                var value2 = Calculate(value1, buttonY);
                numbers.Add(Calculate(value2, buttonZ));
            }
        }
    }

    return numbers.Sum();

}

static int Calculate(int value, string button)
{
    if (button is ['[',_,']'])
    {
        return int.Parse(value == 0 ? button[1].ToString() : string.Concat(value.ToString(),button[1].ToString()));
    }

    if (button is ['[', '*', _, ']'])
    {
        return value * int.Parse(button[2].ToString());
    }
    
    if (button is ['[', '/', _, ']'])
    {
        return value / int.Parse(button[2].ToString());
    }

    if (button.Equals("[oct]"))
    {
        return Convert.ToInt32(Convert.ToString(value, 8));
    }

    if (button.Equals("[bksp]"))
    {
        var resultString = value.ToString();
        return value != 0 ? int.Parse( resultString.Length > 1 ? resultString[..^1] : resultString) : value;
    }

    if (button is ['[', _, '-', '>', _, ']'])
    {
        return value == 0 ? int.Parse(button[4].ToString()) : int.Parse(value.ToString().Replace(button[1], button[4]));
    }

    return 0;
}

Console.WriteLine(Microwave("input7.txt"));


// Part 2

static int MicrowaveUnlimited(string filepath)
{
    var buttons = File.ReadAllText(filepath)
        .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

    var numbers = new HashSet<int> { 0 };
    var value = 0;
    IterateButtons(buttons, value, numbers);
    return numbers.Sum();
}

static void IterateButtons(string[] buttons, int value, HashSet<int> numbers)
{
    numbers.Add(value);
    foreach (var button in buttons)
    {
        var v = Calculate(value, button);
        if (v > 9999)
            continue;
        if (numbers.Contains(v))
            continue;
        IterateButtons(buttons, v, numbers);
    }
}


Console.WriteLine(MicrowaveUnlimited("input7.txt"));
