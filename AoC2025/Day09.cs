using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day09
{
    [Theory]
    [InlineData("AoC2025.Input.09s.txt", 50, 10)]
    [InlineData("AoC2025.Input.09.txt", 4750297200, 500)]
    [InlineData("AoC2025.Input.09s.txt", 40, 1)]
    [InlineData("AoC2025.Input.09.txt", 7759107121385, 1)]
    public void Puzzle(string inputFile, long expected, int iterations)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var positions = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
            .Select((x, i) => x.Split(',').Select(long.Parse).ToArray())
            .ToArray();

        long largestArea = 0;
        for(var i = 0; i < positions.Length; i++)
        {
            for(var j = i + 1; j < positions.Length; j++)
            {
                var h = Math.Abs(positions[i][0] - positions[j][0]) + 1;
                var w = Math.Abs(positions[i][1] - positions[j][1]) + 1;
                var area = h * w;
                if(largestArea < area)
                    largestArea = area;
            }
        }

      
        Assert.Equal(expected, largestArea);
    }




}
