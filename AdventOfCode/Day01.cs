namespace AdventOfCode;

internal class Day01 : BaseDay
{
    private readonly string _input;

    public Day01()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        return new (_input.Sum(c => c is '(' ? 1 : c is ')' ? -1 : 0).ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var currentFloor = 0;
        int i = 0;
        for (; i < _input.Length; i++)
        {
            var c = _input[i];
            currentFloor += c is '(' ? 1 : c is ')' ? -1 : 0;

            if (currentFloor < 0)
                break;
        }

        return new((i + 1).ToString());
    }
}
