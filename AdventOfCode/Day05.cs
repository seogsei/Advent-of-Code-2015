namespace AdventOfCode;

internal class Day05 : BaseDay
{
    private readonly string _input;

    public Day05()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var repeatingCharsSearchValues = System.Buffers.SearchValues.Create(
        Enumerable.Range('a', 'z' - 'a' + 1).Select(n => new string((char)n, 2)).ToArray(), StringComparison.Ordinal);

        var badPairsSearchValues = System.Buffers.SearchValues.Create(
        [
            "ab", "cd", "pq", "xy"
        ], StringComparison.Ordinal);

        var niceStrings = _input.Split(Environment.NewLine)
            .Where(r =>
            {
                if (r.Count(c => "aeiou".Contains(c)) < 3)
                {
                    return false;
                }

                if (!r.ContainsAny(repeatingCharsSearchValues))
                {
                    return false;
                }

                if (r.ContainsAny(badPairsSearchValues))
                {
                    return false;
                }

                return true;
            });
        return new(niceStrings.Count().ToString());    
    }

    public override ValueTask<string> Solve_2()
    {
        var niceStrings = _input.Split(Environment.NewLine)
            .Where(r =>
            {
                var hasRepeatingPair = false;
                for(int i = 0; i < r.Length - 3; i++)
                {
                    var pair = r.Substring(i, 2);
                    if(r.IndexOf(pair, i + 2) != -1)
                    {
                        hasRepeatingPair = true;
                        break;
                    }
                }

                if (!hasRepeatingPair)
                {
                    return false;
                }

                if (!r.Zip(r.Skip(2)).Any(pair => pair.First == pair.Second))
                {
                    return false;
                }

                return true;
            });
        return new(niceStrings.Count().ToString());
    }
}
