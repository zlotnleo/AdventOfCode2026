var (seed, start, length) = ReadInput();

var part1 = Solve(seed, start, length);
Console.WriteLine(part1);

var part2 = Solve(seed, start + 100000000000000, length);
Console.WriteLine(part2);

return;

static string Solve(string seed, long start, int length)
{
    var password = new char[length];
    for (var i = 0; i < length; i++)
    {
        password[i] = GetCharAt(seed, start - 1 + i);
    }

    return new string(password);
}

static char GetCharAt(string seed, long index)
{
    while (index >= seed.Length)
    {
        // index < Length at step = seed.Length + step * (step + 1) / 2
        var step = (long)((Math.Sqrt(1 + 8 * (index - seed.Length)) - 1) / 2) + 1;
        var prevStepLength = seed.Length + (step - 1) * step / 2;
        index = 2 * (step - 1) + prevStepLength - index;
    }

    return seed[(int)index];
}

static (string, int, int) ReadInput()
{
    var lines = File.ReadAllLines("input.txt");
    return (
        lines[0]["Seed: ".Length..],
        int.Parse(lines[1]["Password start: ".Length..]),
        int.Parse(lines[2]["Password length: ".Length..])
    );
}