namespace Advent26.Days;

public class Day02() : IDay
{
    public enum Spot
    {
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet,
    }

    public async Task<string> RunAsync()
    {
        TestRuns();

        var programCode = await File.ReadAllTextAsync("Input/day02.txt");
        var distance = RunProgram(programCode, false);
        var distanceRearranged = RunProgram(programCode, true);

        return $"Total distance: {distance}\nTotal distance rearranged: {distanceRearranged}";
    }

    private static void TestRuns()
    {
        var inputs = new Dictionary<Test, int>()
        {
            [new("obbvb", false)] = 16,
            [new("roygbv", false)] = 11,
            [new("vbgyor", false)] = 30,
            [new("vvvvvv", false)] = 35,
            [new("rybryb", true)] = 32,
            [new("vrvbvg", true)] = 33,
            [new("groovyyoyo", true)] = 55,
            [new("roygbvroygbvroygbv", true)] = 103,
        };

        foreach (var (test, expected) in inputs)
        {
            var distance = RunProgram(test.Code, test.Rearrange);

            if (distance != expected)
            {
                throw new InvalidOperationException($"Program '{test.Code}' expected to walk for {expected} steps; but walked for {distance}");
            }
        }
    }

    private static int RunProgram(string code, bool rearrange = false)
    {
        var program = ParseProgram(code);

        if (rearrange)
        {
            program = Rearrange(program);
        }

        var currentSpot = Spot.Red;
        var distanceWalked = 0;

        foreach (var spot in program)
        {
            var dist = Step(currentSpot, spot);
            distanceWalked += dist;
            currentSpot = spot;
        }

        return distanceWalked;
    }

    private static List<Spot> ParseProgram(string code)
    {
        var program = new List<Spot>();

        foreach (var ch in code)
        {
            Spot? inst = ch switch
            {
                'r' => Spot.Red,
                'o' => Spot.Orange,
                'y' => Spot.Yellow,
                'g' => Spot.Green,
                'b' => Spot.Blue,
                'v' => Spot.Violet,
                _ => null,
            };

            if (inst.HasValue)
            {
                program.Add(inst.Value);
            }
        }

        return program;
    }

    private static int Step(Spot current, Spot to)
    {
        // better play it safe and simulate each step
        var dist = 0;
        do
        {
            current = GetNext(current);
            dist++;
        } while (current != to);

        return dist;
    }

    private static Spot GetNext(Spot current)
    {
        var next = current + 1;
        if (next > Spot.Violet)
        {
            next = Spot.Red;
        }

        return next;
    }

    private static List<Spot> Rearrange(List<Spot> program)
    {
        // goal: get highest distance possible.
        // start with red, go reverse: r -> v -> b -> g ....

        // kinda ugly

        var prog = program.OrderByDescending(q => q).ToList();
        var redStart = prog.IndexOf(Spot.Red);
        var redCount = prog.Count(q => q == Spot.Red);
        var reds = prog.Slice(redStart, redCount);
        reds.AddRange(prog[..redStart]);

        return reds;
    }

    private record Test(string Code, bool Rearrange);
}
