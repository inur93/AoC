using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day05
{
    [Theory]
    [InlineData("AoC2025.Input.05s.txt", 3, 14)]
    [InlineData("AoC2025.Input.05.txt", 509, 336790092076620)]
    public void Puzzle(string inputFile, long expected, long extedTotalFreshIngredients)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var lines = content.Split("\r\n");
        var splitIndex = Array.IndexOf(lines, "");
        List<(long from, long to)> ranges = lines[0..splitIndex]
            .Select(x => x.Split('-'))
            .Select(x => (long.Parse(x[0]), long.Parse(x[1])))
            .ToList();

        var availableIngredients = lines[(splitIndex + 1)..].Select(long.Parse);
        var mergedRanges = new List<(long from, long to)>();
        foreach (var range in ranges)
        {
            var newFrom = range.from;
            var newTo = range.to;
            List<(long from, long to)> toRemove = [];

            foreach (var existingRange in mergedRanges)
            {
                if (existingRange.to < newFrom || existingRange.from > newTo) continue;
                // left overlap
                if (existingRange.from <= newFrom) newFrom = existingRange.to + 1;
                // right overlap 
                if (existingRange.to >= newTo) newTo = existingRange.from - 1;
                // cover full range
                if (existingRange.from <= newFrom && existingRange.to >= newTo)
                {
                    newFrom = 1;
                    newTo = -1; // ensure a invalid range
                    break;
                }

                // center
                if (existingRange.from >= newFrom && existingRange.to <= newTo)
                {
                    toRemove.Add(existingRange);
                }
            }

            foreach(var item in toRemove)
            {
                mergedRanges.Remove(item);
            }

            if (newFrom <= newTo)
            {
                mergedRanges.Add((newFrom, newTo));
            }

        }

        int freshIngredients = 0;
        foreach (var ingredient in availableIngredients)
        {
            if (mergedRanges.Any(r => ingredient >= r.from && ingredient <= r.to))
            {
                freshIngredients++;
            }
        }

        Assert.Equal(extedTotalFreshIngredients, mergedRanges.Sum(r => r.to - r.from + 1));
        Assert.Equal(expected, freshIngredients);
    }
}
