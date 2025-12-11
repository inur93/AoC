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

    public record Node(string State, int Iteration, Node? Previous = null);

    [Theory]
    [InlineData("AoC2025.Input.10s.txt", 7, 10)]
    [InlineData("AoC2025.Input.10.txt", 385, 500)]
    //[InlineData("AoC2025.Input.10s.txt", 40, 1)]
    //[InlineData("AoC2025.Input.10.txt", 7759107121385, 1)]
    public void Puzzle(string inputFile, long expected, int iterations)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var machines = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Select(x => new Machine(x.Split(' ')));

        long actual = 0;
        foreach (var machine in machines)
        {
            HashSet<string> visited = new HashSet<string>();
            var target = new string(machine.IndicatorLights);
            Node? winner = null;
            Queue<Node> queue = new Queue<Node>([new Node(new string('.', machine.IndicatorLights.Length), 0)]);
            do
            {
                var node = queue.Dequeue();
                if (node.State == target)
                {
                    winner = node;
                    actual += node.Iteration;
                    break;
                }
                foreach (var button in machine.Buttons)
                {
                    char[] next = node.State.ToCharArray();
                    foreach (var index in button)
                    {
                        next[index] = next[index] == '.' ? '#' : '.';
                    }
                    var nextStr = new string(next);
                    if (!visited.Contains(nextStr))
                    {
                        visited.Add(nextStr);
                        queue.Enqueue(new Node(nextStr, node.Iteration + 1, node));
                    }
                }
            }
            while (queue.Count > 0);
        }

        Assert.Equal(expected, actual);
    }
}
