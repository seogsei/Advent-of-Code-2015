namespace AdventOfCode;

internal class Day03 : BaseDay
{
    private readonly string _input;

    public Day03()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        int x = 0;
        int y = 0;
        var set = new HashSet<(int,int)>
        {
            (x, y)
        };

        foreach (var c in _input)
        {
            switch(c)
            {
                case '>':
                    x++; break;
                case '<':
                    x--; break;
                case '^':
                    y ++; break;
                case 'v':
                    y--; break;
            }

            set.Add((x, y));
        }

        return new(set.Count.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        int x = 0;
        int y = 0;

        int other_X = 0;
        int other_Y = 0;

        var set = new HashSet<(int, int)>
        {
            (x, y)
        };

        foreach (var c in _input)
        {
            switch (c)
            {
                case '>':
                    x++; break;
                case '<':
                    x--; break;
                case '^':
                    y++; break;
                case 'v':
                    y--; break;
            }

            set.Add((x, y));

            (x, other_X) = (other_X, x);
            (y, other_Y) = (other_Y, y);
        }

        return new(set.Count.ToString());
    }
}
