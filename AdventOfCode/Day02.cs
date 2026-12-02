namespace AdventOfCode;

internal class Day02 : BaseDay
{
    private readonly string _input;

    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var total = _input.Split(Environment.NewLine)
            .Select(r => r.Split('x')
            .Select(int.Parse).ToArray())
            .Sum(dim => 
            {
                int lw = dim[0] * dim[1];
                int wh = dim[1] * dim[2];
                int lh = dim[0] * dim[2];
                return 2L * (lw + wh + lh) + Math.Min(lw, Math.Min(wh, lh));
            });

        return new(total.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var total = _input.Split(Environment.NewLine)
            .Select(r => r.Split('x')
            .Select(int.Parse).ToArray())
            .Sum(dim =>
            {
                return 2L * (dim.Sum() - dim.Max()) + dim.Aggregate(1, (acc, d) => acc * d);
            });

        return new(total.ToString());
    }
}
