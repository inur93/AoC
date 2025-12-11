using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day07
{
    [Theory]
    [InlineData("AoC2025.Input.07s.txt", 21, false)]
    [InlineData("AoC2025.Input.07.txt", 1638, false)]
    [InlineData("AoC2025.Input.07s.txt", 40, true)]
    [InlineData("AoC2025.Input.07.txt", 7759107121385, true)]
    public void Puzzle(string inputFile, long expected, bool countTimelines)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var table = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.ToCharArray())
            .ToArray();

        var startX = table[0].IndexOf("S");
        long[][] totalCounts = table.Select(x => x.Select(y => y == '^' ? -1L : 0).ToArray()).ToArray();
        
        var splits = countTimelines ? Shoot2(startX, 1, totalCounts) : Shoot(startX, 1, table);

        //File.WriteAllLines(inputFile + "_out.txt", table.Select(x => string.Concat(x)));
        //File.WriteAllLines(inputFile + "_out_alt.txt", totalCounts.Select(x => string.Concat(x.Select(ch => string.Format("{0}{1}", new string(' ', 3 - ch.ToString().Length), ch)))));
        Assert.Equal(expected, splits);
    }

    public int Shoot(int x, int y, char[][] map)
    {
        if (y < 0 || y >= map.Length || x < 0 || x >= map[y].Length)
        {
            return 0;
        }

        var val = map[y][x];

        if (val == '^')
        {
            var left = Shoot(x - 1, y, map);
            var right = Shoot(x + 1, y, map);
            return 1 + left + right;
        }

        if (val == '|') return 0;

        map[y][x] = '|';
        return Shoot(x, y + 1, map);
    }
    public long Shoot2(int x, int y, long[][] map)
    {
        if (y < 0 || y >= map.Length || x < 0 || x >= map[y].Length)
        {
            return 1;
        }

        long val = map[y][x];

        if (val == -1) // splitter
        {
            var left = Shoot2(x - 1, y, map);
            var right = Shoot2(x + 1, y, map);
            map[y][x] = left + right;
            return left + right;
        }

        if (val > 0) return val;

        map[y][x] = Shoot2(x, y + 1, map);
        return map[y][x];
    }



}
