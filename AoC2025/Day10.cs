using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day10
{
    public record Machine(string[] parts)
    {
        public char[] IndicatorLights = parts[0].Trim('[', ']').ToCharArray();

        public List<int[]> Buttons = parts[1..^1]
            .Select(x => x.Trim('(', ')').Split(',').Select(int.Parse).ToArray())
            .ToList();

        public int[] Joltages = parts[^1].Trim('{', '}').Split(',').Select(int.Parse).ToArray();
    }

    public record Node(string Indicator, int[] Joltages, int Iteration, /*Node? Previous = null,*/ bool IndicatorInvalid = false, bool JoltagesInvalid = false);

    [Theory]
    [InlineData("AoC2025.Input.10s.txt", 7, 33)]
    [InlineData("AoC2025.Input.10.txt", 385, 500)]
    //[InlineData("AoC2025.Input.10s.txt", 40, 1)]
    //[InlineData("AoC2025.Input.10.txt", 7759107121385, 1)]
    public void Puzzle(string inputFile, long expectedPresses, int expectedJoltages)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var machines = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Select(x => new Machine(x.Split(' ')));

        long actualPresses = 0;
        long actualJoltagesPresses = 0;
        foreach (var machine in machines)
        {
            HashSet<string> visited = new HashSet<string>();
            var indicatorTarget = new string(machine.IndicatorLights);
            Node? indicatorWinner = null;
            Node? joltageWinner = null;
            Queue<Node> queue = new Queue<Node>([new Node(new string('.', machine.IndicatorLights.Length), new int[machine.IndicatorLights.Length], 0)]);

            var combinations = 1;
            foreach(var button in machine.Buttons)
            {
                var maxToggle = int.MaxValue;
                foreach(var index in button)
                {
                    maxToggle = Math.Min(machine.Joltages[index], maxToggle);
                }


            }

            do
            {
                var node = queue.Dequeue();
                if (node.Indicator == indicatorTarget && indicatorWinner is null)
                {
                    indicatorWinner = node;
                    actualPresses += node.Iteration;
                }
              
                foreach (var button in machine.Buttons)
                {
                    char[] next = node.Indicator.ToCharArray();
                    int[] nextJoltages = [.. node.Joltages];
                    bool invalidJoltages = node.JoltagesInvalid;
                    foreach (var index in button)
                    {
                        next[index] = next[index] == '.' ? '#' : '.';
                       
                    }

                    var nextStr = new string(next);
                    visited.Add(nextStr);
                    var invalidIndicator = node.IndicatorInvalid || visited.Contains(nextStr);
                    if (!invalidIndicator || !invalidJoltages)
                    {
                        queue.Enqueue(new Node(nextStr, nextJoltages, node.Iteration + 1, /*node,*/ invalidIndicator, invalidJoltages));
                    }
                }
            }
            while (queue.Count > 0);
        }

        Assert.Equal(expectedPresses, actualPresses);
        Assert.Equal(expectedJoltages, actualJoltagesPresses);
    }

    public bool SequenceEqual(int[] a, int[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i]) return false;
        }
        return true;
    }
}
