using System.Text.RegularExpressions;

namespace AoC2026;

public partial class Day05
{
    #region TestData
    private const string ActualInput = @"[bksp] [0->3] [*6] [7] [oct] [*8] [1] [1->9] [/2]";

    private const string TestInput = @"[9] [*9] [/2] [1->9] [oct] [bksp]";

    #endregion

    [Theory]
    [InlineData(TestInput, 1)]
    [InlineData(ActualInput, 2)]
    public void Puzzle1(string input, long expected)
    {

    }

    [Theory]
    [InlineData(TestInput, 1)]
    [InlineData(ActualInput, 2)]
    public void Puzzle2(string input, long expected)
    {
    }

    private static IEnumerable<IOperation[]> GetOperations(string input, int maxCombinations)
    {
        var operations = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x =>
        {
            if (MultiplyOperation.OpMultiply().IsMatch(x)) return new MultiplyOperation(x);
            if (DivideOperation.OpDivide().IsMatch(x)) return new DivideOperation(x);
            if (ReplaceOperation.OpReplace().IsMatch(x)) return new ReplaceOperation(x);
            if (OctalOperation.OpOct().IsMatch(x)) return new OctalOperation(x);
            if (BackspaceOperation.OpBackspace().IsMatch(x)) return new BackspaceOperation(x);
            if (AppendOperation.OpAppend().IsMatch(x)) return new AppendOperation(x);
            throw new NotImplementedException($"Operation {x} not implemented");
        }).ToArray();

        while (true)
        {
            for (var i = 0; i < operations.Length; i++)
            {

                var currentOperation = operations[i];
                var currentValue = new char[] { '0' };
                for (var j = 0; j < operations.Length; j++)
                {
                    if (i == j) continue;
                    currentValue = Compute(currentValue, operations[j]);
                }
                yield return new string[] { currentOperation, new string(currentValue) };
            }
        }
    }


    private static char[] Compute(char[] currentValue, string operation)
    {
        foreach (var regex in _operations)
        {
            if (regex.IsMatch(operation))
            {
                var match = regex.Match(operation);
                return regex switch
                {
                    var r when r == OpMultiply() => ,
                    var r when r == OpDivide() => [.. $"{int.Parse(currentValue) / int.Parse(match.Groups[1].Name)}"],
                    var r when r == OpReplace() => Replace(currentValue, match.Groups[1].Name, match.Groups[2].Name),
                    var r when r == OpOct() => Decimal2Octal(currentValue),
                    var r when r == OpBackspace() => currentValue[..^1],
                    var r when r == OpAppend() => [.. currentValue, match.Groups[1].Name[0]],
                    _ => throw new NotImplementedException($"Operation {operation} not implemented")
                };
            }
        }
        return currentValue;
    }

    private static char[] Decimal2Octal(char[] currentValue)
    {
        var decimalValue = int.Parse(currentValue);
        var octalValue = Convert.ToString(decimalValue, 8);
        return octalValue.ToCharArray();
    }

    private static char[] Replace(char[] currentValue, string oldValue, string newValue)
    {
        currentValue.Replace(char.Parse(oldValue), char.Parse(newValue));
        return currentValue;
    }

    private interface IOperation
    {
        char[] Apply(char[] currentValue);

        bool IsStartingCandidate();
    }

    private partial class MultiplyOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[\*(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex OpMultiply();

        public int Factor { get; } = int.Parse(OpMultiply().Match(operation).Groups[1].Name);

        public char[] Apply(char[] currentValue)
        {
            return [.. $"{int.Parse(currentValue) * Factor}"];
        }

        public bool IsStartingCandidate()
        {
            return false;
        }
    }

    private partial class DivideOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[\\(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex OpDivide();
        public int Divisor { get; } = int.Parse(OpDivide().Match(operation).Groups[1].Name);
        public char[] Apply(char[] currentValue)
        {
            return [.. $"{int.Parse(currentValue) / Divisor}"];
        }

        public bool IsStartingCandidate()
        {
            return false;
        }
    }

    private partial class ReplaceOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[(\d+)->(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex OpReplace();
        public string OldValue { get; } = OpReplace().Match(operation).Groups[1].Name;
        public string NewValue { get; } = OpReplace().Match(operation).Groups[2].Name;
        public char[] Apply(char[] currentValue)
        {
            currentValue.Replace(char.Parse(OldValue), char.Parse(NewValue));
            return currentValue;
        }
        public bool IsStartingCandidate()
        {
            return OldValue == "0";
        }
    }

    private partial class OctalOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[oct\]", RegexOptions.Compiled)]
        public static partial Regex OpOct();
        public char[] Apply(char[] currentValue)
        {
            var decimalValue = int.Parse(currentValue);
            var octalValue = Convert.ToString(decimalValue, 8);
            return octalValue.ToCharArray();
        }
        public bool IsStartingCandidate()
        {
            return false;
        }
    }

    private partial class BackspaceOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[bksp\]", RegexOptions.Compiled)]
        public static partial Regex OpBackspace();
        public char[] Apply(char[] currentValue)
        {
            return currentValue[..^1];
        }
        public bool IsStartingCandidate()
        {
            return false;
        }
    }

    private partial class AppendOperation(string operation) : IOperation
    {
        [GeneratedRegex(@"\[(\d+)\]", RegexOptions.Compiled)]
        public static partial Regex OpAppend();
        public char Digit { get; } = OpAppend().Match(operation).Groups[1].Name[0];
        public char[] Apply(char[] currentValue)
        {
            return [.. currentValue, Digit];
        }
        public bool IsStartingCandidate()
        {
            return true;
        }
    }
}