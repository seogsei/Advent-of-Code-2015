using System.Text.RegularExpressions;

namespace AdventOfCode
{
    internal class Day06 : BaseDay
    {
        private readonly string _input;

        public Day06()
        {
            _input = File.ReadAllText(InputFilePath);
        }

        public override ValueTask<string> Solve_1()
        {
            bool[] lights = new bool[1000*1000];
            string pattern = @"(turn on|turn off|toggle) (\d+),(\d+) through (\d+),(\d+)";
            
            foreach (var line in _input.Split(Environment.NewLine))
            {
                var match = Regex.Match(line, pattern);

                Func<bool,bool> operation = match.Groups[1].Value switch
                {
                    "turn on" => (bool input) => true,
                    "turn off" => (bool input) => false,
                    "toggle" => (bool input) => !input,
                    _ => null
                };

                int xStart = int.Parse(match.Groups[2].Value);
                int yStart = int.Parse(match.Groups[3].Value);

                int xEnd = int.Parse(match.Groups[4].Value);
                int yEnd = int.Parse(match.Groups[5].Value);

                for (int y = yStart; y <= yEnd; y++)
                {
                    for (int x = xStart; x <= xEnd; x++)
                    {
                        lights[x + y * 1000] = operation(lights[x + y * 1000]);
                    }
                }
            }

            return new(lights.Count(true).ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            int[] lights = new int[1000 * 1000];
            string pattern = @"(turn on|turn off|toggle) (\d+),(\d+) through (\d+),(\d+)";

            foreach (var line in _input.Split(Environment.NewLine))
            {
                var match = Regex.Match(line, pattern);

                Func<int, int> operation = match.Groups[1].Value switch
                {
                    "turn on" => (int input) => input + 1,
                    "turn off" => (int input) => Math.Max(0, input - 1),
                    "toggle" => (int input) => input + 2,
                    _ => null
                };

                int xStart = int.Parse(match.Groups[2].Value);
                int yStart = int.Parse(match.Groups[3].Value);

                int xEnd = int.Parse(match.Groups[4].Value);
                int yEnd = int.Parse(match.Groups[5].Value);

                for (int y = yStart; y <= yEnd; y++)
                {
                    for (int x = xStart; x <= xEnd; x++)
                    {
                        lights[x + y * 1000] = operation(lights[x + y * 1000]);
                    }
                }
            }

            return new(lights.Sum().ToString());
        }
    }
}
