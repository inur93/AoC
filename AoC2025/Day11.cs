using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2025;

public class Day11
{
    public record Device(string Name, string[] Outputs)
    {
        public bool Visited { get; set; }
    }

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

        var paths = Visit(start, lookup, target.Name, requiredDevices, [])
            .ToList();

        //paths = paths
        //    .Where(x => requiredDevices.All(rd => x.Contains(rd)))
        //    .ToList();

        Assert.Equal(expectedPaths, paths.Count);
    }

    public List<List<string>> Visit(
        Device device,
        Dictionary<string, Device> devices,
        string target,
        string[] toMatch,
        Dictionary<string, List<List<string>>> cache)
    {
        if (device.Name == target)
        {
            return toMatch.Length == 0 ? [[device.Name]] : [];
        }

        device.Visited = true;

        //if (cache.TryGetValue(device.Name, out var cachedPaths))
        //{
        //    return cachedPaths;
        //}

        foreach(var d in device.Outputs)
        {
            if (toMatch.Contains(d))
            {

            }
        }

        var paths = device.Outputs
            .Select(x => devices[x])
            .Select(d => Visit(d, devices, target, [.. toMatch.Where(tm => tm != d.Name)], cache))
            .SelectMany(x => x.Select(y => new List<string>(y) { device.Name }))
            .ToList();

        //cache[device.Name] = paths;
        return paths;
    }
}
