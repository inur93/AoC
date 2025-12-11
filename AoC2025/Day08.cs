using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day08
{
    public record Junction(long[] values, long id)
    {
        public long X => values[0];
        public long Y => values[1];

        public long Z => values[2];
        public long Id => id;

        public double Distance(Junction junction)
        {
            return Math.Sqrt(Math.Pow(X - junction.X, 2) + Math.Pow(Y - junction.Y, 2) + Math.Pow(Z - junction.Z, 2));
        }
    }
    [Theory]
    [InlineData("AoC2025.Input.08s.txt", 40, 10)]
    [InlineData("AoC2025.Input.08.txt", 0, 500)]
    [InlineData("AoC2025.Input.08s.txt", 40, 1)]
    [InlineData("AoC2025.Input.08.txt", 7759107121385, 1)]
    public void Puzzle(string inputFile, long expected, int iterations)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var junctions = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
            .Select((x, i) => new Junction(x.Split(',').Select(long.Parse).ToArray(), i))
            .ToArray();

        // circuit id, list of junction ids
        Dictionary<long, List<long>> circuits = junctions.ToDictionary(x => x.Id, x => new List<long> { x.Id });
        // junction id, circuit id
        Dictionary<long, long> circuitLookup = junctions.ToDictionary(x => x.Id, x => x.Id); ;
        // junction 1 id + junction 2 id, distance
        Dictionary<(long id1, long id2), double> distances = [];

        for (int i = 0; i < junctions.Length; i++)
        {
            for (int j = i + 1; j < junctions.Length; j++)
            {
                var dist = junctions[i].Distance(junctions[j]);
                distances[(junctions[i].Id, junctions[j].Id)] = dist;
            }
        }

        var sortedDistances = distances.OrderBy(x => x.Value).ToArray();
        var iterationCount = 1;
        var processedJunction = new HashSet<long>();
        foreach (var pair in sortedDistances)
        {
            if (circuitLookup[pair.Key.id1] != circuitLookup[pair.Key.id2])
            {
                var circuit1Id = circuitLookup[pair.Key.id1];
                var circuit2Id = circuitLookup[pair.Key.id2];

                var circuit1 = circuits[circuit1Id];
                var circuit2 = circuits[circuit2Id];

                // merge circuit2 into circuit1
                foreach(var junctionId in circuit2)
                {
                    circuit1.Add(junctionId);
                    circuitLookup[junctionId] = circuit1Id;
                }
                circuits.Remove(circuit2Id);

                iterationCount++;
                if (iterationCount >= iterations)
                {
                    break;
                }
            }
        }

        var sortedCircuits = circuits.Values.OrderByDescending(x => x.Count).ToArray();

        long actual = 1;
        for (int i = 0; i < 3; i++)
        {
            actual *= sortedCircuits[i].Count;
        }
        Assert.Equal(expected, actual);
    }




}
