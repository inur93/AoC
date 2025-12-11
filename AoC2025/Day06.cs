using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day06
{
    [Theory]
    [InlineData("AoC2025.Input.06s.txt", 4277556, 3, false)]
    [InlineData("AoC2025.Input.06.txt", 4412382293768, 4, false)]
    [InlineData("AoC2025.Input.06s.txt", 3263827, 3, true)]
    [InlineData("AoC2025.Input.06.txt", 7858808482092, 4, true)]
    public void Puzzle(string inputFile, long expected, int rowNum, bool readCols)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var lines = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        var values = readCols ? GetValuesReadAsColumns(lines) : GetValuesReadAsRows(lines);
        Assert.Equal(expected, values.Sum());
    }

    private IEnumerable<long> GetValuesReadAsRows(string[] lines)
    {
        var table = lines.Select(x => x.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToArray()).ToArray();
        var rowNum = lines.Length - 1;
        for (var col = 0; col < table[0].Length; col++)
        {
            var sum = long.Parse(table[0][col]);
            for (var row = 1; row < rowNum; row++)
            {
                var num = long.Parse(table[row][col]);
                if (table[rowNum][col] == "*") sum *= num;
                else sum += num;
            }
            yield return sum;
        }
    }
    private IEnumerable<long> GetValuesReadAsColumns(string[] lines)
    {
        var maxCols = lines.Max(x => x.Length);
        var numRows = lines.Length - 1;
        var op = ' ';
        var numbers = new List<long>();
        for (var col = 0; col <= maxCols; col++)
        {
            List<char> values = [];
            if (col == maxCols || lines[numRows][col] != ' ')
            {
                if(op != ' ') // not first
                {
                    long sum = op == '*' ? 1 : 0;
                    foreach (var num in numbers)
                    {
                        if (op == '*') sum *= num;
                        else sum += num;
                    }
                    yield return sum;
                    numbers.Clear();
                }
                if (col == maxCols) break;
                op = lines[numRows][col];
            }
            for (var row = 0; row < numRows; row++)
            {
                if (lines[row][col] != ' ') values.Add(lines[row][col]);
            }

            if (values.Count > 0)
            {
                numbers.Add(int.Parse(values.ToArray(), NumberStyles.Number, CultureInfo.InvariantCulture));
            }
        }
    }
}
