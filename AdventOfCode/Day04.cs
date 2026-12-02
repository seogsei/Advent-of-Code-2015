namespace AdventOfCode;

internal class Day04 : BaseDay
{
    private readonly string _input;

    public Day04()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        Span<byte> input = stackalloc byte[64];
        Span<byte> hash = stackalloc byte[32];

        var inputLength = System.Text.Encoding.ASCII.GetBytes(_input, input);

        for (int i = 1; i < int.MaxValue; i++)
        {
            var seedLength = System.Text.Encoding.ASCII.GetBytes(i.ToString(), input[inputLength..]);
            var totalLength = inputLength + seedLength;

            GenerateMD5Hash(input[..totalLength], hash);

            if (hash[0] is not 0 | hash[1] is not 0 | hash[2] > 15)
            {
                continue;
            }

            return new(i.ToString());
        }

        throw new Exception();
    }

    public override ValueTask<string> Solve_2()
    {
        Span<byte> input = stackalloc byte[64];
        Span<byte> hash = stackalloc byte[32];

        var inputLength = System.Text.Encoding.ASCII.GetBytes(_input, input);

        for (int i = 1; i < int.MaxValue; i++)
        {
            var seedLength = System.Text.Encoding.ASCII.GetBytes(i.ToString(), input[inputLength..]);
            var totalLength = inputLength + seedLength;

            GenerateMD5Hash(input[..totalLength], hash);

            if (hash[0] is not 0 | hash[1] is not 0 | hash[2] is not 0)
            {
                continue;
            }

            return new(i.ToString());
        }

        throw new Exception();
    }

    private static void GenerateMD5Hash(ReadOnlySpan<byte> input, Span<byte> hash)
    {
        _ = System.Security.Cryptography.MD5.HashData(input, hash);
    }
}
