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