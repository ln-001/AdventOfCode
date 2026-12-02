using System;
using System.IO;
using System.Linq;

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
