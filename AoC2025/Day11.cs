using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day11
{
    public record Device(string Name, string[] Outputs);

    [Theory]
    [InlineData("AoC2025.Input.11s.txt", 5, "you", new string[0])]
    [InlineData("AoC2025.Input.11.txt", 699, "you", new string[0])]
    [InlineData("AoC2025.Input.11s1.txt", 2, "svr", new string[] { "dac", "fft" })]
    [InlineData("AoC2025.Input.11.txt", 699, "svr", new string[] { "dac", "fft" })]
    public void Puzzle(string inputFile, long expectedPaths, string startName, string[] requiredDevices)
    {
        // get input from embedded resource
        var assembly = Assembly.GetExecutingAssembly();
        Stream input = assembly.GetManifestResourceStream(inputFile);
        // use text reader
        using StreamReader reader = new StreamReader(input);
        string content = reader.ReadToEnd();

        var devices = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Split(": "))
            .Select(x => new Device(x[0], x[1].Split(' ')))
            .ToList();

        var start = devices.First(x => x.Name == startName);
        var lookup = devices.ToDictionary(x => x.Name);
        var target = new Device("out", []);
        lookup[target.Name] = target;

        var paths = Visit(start, lookup, target.Name, 0, [])
            .ToList();

        paths = paths
            .Where(x => requiredDevices.All(rd => x.Contains(rd)))
            .ToList();

        Assert.Equal(expectedPaths, paths.Count);
    }

    public IEnumerable<List<string>> Visit(Device device, Dictionary<string, Device> devices, string target, int depth, HashSet<string> visited)
    {
        // running around in circles..
        if (depth >= devices.Count || visited.Contains(device.Name)) yield break;
        

        if (device.Name == target)
        {
            yield return [device.Name];
            yield break;
        }

        //visited.Add(device.Name);
        foreach (var d in device.Outputs)
        {
            var childPaths = Visit(devices[d], devices, target, depth + 1, visited);
            foreach (var p in childPaths)
            {
                p.Add(device.Name);
                yield return p;
            }
        }

    }
}
