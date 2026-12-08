using System.Text.RegularExpressions;

namespace AoC2026;

public partial class Day05
{
    #region TestData
    private const string ActualInput = @"[bksp] [0->3] [*6] [7] [oct] [*8] [1] [1->9] [/2]";

    private const string TestInput = @"[9] [*9] [/2] [1->9] [oct] [bksp]";

    #endregion

    [Theory]
    [InlineData(TestInput, 4268)]
    [InlineData(ActualInput, 14771)]
    public void Puzzle1(string input, long expected)
    {
        var operations = GetOperations(input).ToList();
        var nums = new HashSet<long>();
        var result = Visit(0, operations, 0, 3, nums).Sum();
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(TestInput, 35332647)]
    [InlineData(ActualInput, 43203833)]
    public void Puzzle2(string input, long expected)
    {
        var operations = GetOperations(input).ToList();
        var nums = new HashSet<long>();
        var result = Visit(0, operations, 9999, nums).Sum();
        Assert.Equal(expected, result);
    }


    private static HashSet<long> Visit(long currentValue, IEnumerable<IOperation> operations, int depth, int maxDepth, HashSet<long> results)
    {
        if (depth >= maxDepth) return results;

        foreach (var operation in operations)
        {
            var newValue = operation.Apply(currentValue);
            if (newValue == 0) continue;
            //if (results.Contains(newValue)) continue; // not sure if this is correct

            results.Add(newValue);

            Visit(newValue, operations, depth + 1, maxDepth, results);
        }

        return results;
    }

    private static HashSet<long> Visit(long currentValue, IEnumerable<IOperation> operations, int maxValue, HashSet<long> results)
    {
        foreach (var operation in operations)
        {
            var newValue = operation.Apply(currentValue);
            if (newValue == 0) continue;
            if (newValue > maxValue) continue;
            if (results.Contains(newValue)) continue; // not sure if this is correct

            results.Add(newValue);

            Visit(newValue, operations, maxValue, results);
        }

        return results;
    }

    private static IEnumerable<IOperation> GetOperations(string input)
    {
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select<string, IOperation>(x =>
        {
            if (MultiplyOperation.Regex().IsMatch(x)) return new MultiplyOperation(x);
            if (DivideOperation.Regex().IsMatch(x)) return new DivideOperation(x);
            if (ReplaceOperation.Regex().IsMatch(x)) return new ReplaceOperation(x);
            if (OctalOperation.Regex().IsMatch(x)) return new OctalOperation();
            if (BackspaceOperation.Regex().IsMatch(x)) return new BackspaceOperation();
            if (AppendOperation.Regex().IsMatch(x)) return new AppendOperation(x);
            throw new NotImplementedException($"Operation {x} not implemented");
        });
    }

    private interface IOperation
    {
        public string Name { get; }
        long Apply(long currentValue);

    }

    private partial class MultiplyOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[\*(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex Regex();

        public string Name { get; } = operation;

        public int Factor { get; } = int.Parse(Regex().Match(operation).Groups[1].Value);

        public long Apply(long currentValue)
        {
            return currentValue * Factor;
        }
    }

    private partial class DivideOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[/(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex Regex();

        public string Name { get; } = operation;

        public int Divisor { get; } = int.Parse(Regex().Match(operation).Groups[1].Value);
        public long Apply(long currentValue)
        {
            return currentValue / Divisor;
        }
    }

    private partial class ReplaceOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[(\d+)->(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex Regex();

        public string Name { get; } = operation;

        public string OldValue { get; } = Regex().Match(operation).Groups[1].Value;
        public string NewValue { get; } = Regex().Match(operation).Groups[2].Value;
        public long Apply(long currentValue)
        {
            var currentValueStr = currentValue.ToString();
            currentValueStr = currentValueStr.Replace(OldValue, NewValue);
            return long.Parse(currentValueStr);
        }
    }

    private partial class OctalOperation : IOperation
    {
        [GeneratedRegex(@"\[oct\]", RegexOptions.Compiled)]
        public static partial Regex Regex();

        public string Name { get; } = "[oct]";
        public long Apply(long currentValue)
        {
            var octalValue = Convert.ToString(currentValue, 8);
            return long.Parse(octalValue);
        }
    }

    private partial class BackspaceOperation : IOperation
    {
        [GeneratedRegex(@"\[bksp\]", RegexOptions.Compiled)]
        public static partial Regex Regex();

        public string Name { get; } = "[bksp]";

        public long Apply(long currentValue)
        {
            var str = currentValue.ToString();

            return str.Length <= 1 ? 0 : long.Parse(str[..^1]);
        }
    }

    private partial class AppendOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex Regex();

        public string Name { get; } = operation;

        public long Digit { get; } = long.Parse(Regex().Match(operation).Groups[1].Value);
        public long Apply(long currentValue)
        {
            return long.Parse(currentValue.ToString() + Digit);
        }
    }
}