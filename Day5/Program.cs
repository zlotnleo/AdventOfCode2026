var buttons = File.ReadAllText("input.txt").Split(' ')
    .Select<string, IButton>(button => button.AsSpan()[1..^1] switch
    {
        [var c] => new Append(c - '0'),
        ['*', var c] => new Multiply(c - '0'),
        ['/', var c] => new Divide(c - '0'),
        [var c1, '-', '>', var c2] => new Replace(c1 - '0', c2 - '0'),
        "oct" => new Octal(),
        "bksp" => new Backspace()
    }).ToList();

Console.WriteLine(Part1(buttons));
Console.WriteLine(Part2(buttons));

return;

static int Part1(List<IButton> buttons)
{
    var seen = new HashSet<int> { 0 };
    var current = new HashSet<int> { 0 };
    for (var i = 0; i < 3; i++)
    {
        current = buttons
            .SelectMany(button => current.Select(button.Press))
            .Where(seen.Add)
            .ToHashSet();
    }

    return seen.Sum();
}

static int Part2(List<IButton> buttons)
{
    var seen = new HashSet<int> { 0 };
    var stack = new Stack<int>();
    stack.Push(0);
    while (stack.TryPop(out var num))
    {
        foreach (var button in buttons)
        {
            var next = button.Press(num);
            if (next < 10000 && seen.Add(next))
            {
                stack.Push(next);
            }
        }
    }

    return seen.Sum();
}

internal interface IButton
{
    int Press(int input);
}

internal record Append(int Value) : IButton
{
    public int Press(int input) => input * 10 + Value;
}

internal record Multiply(int Value) : IButton
{
    public int Press(int input) => input * Value;
}

internal record Divide(int Value) : IButton
{
    public int Press(int input) => input / Value;
}

internal record Replace(int Old, int New) : IButton
{
    public int Press(int input)
    {
        var result = 0;
        var multiplier = 1;
        do
        {
            var digit = input % 10;
            result += (digit == Old ? New : digit) * multiplier;
            multiplier *= 10;
            input /= 10;
        } while (input != 0);

        return result;
    }
}

internal record Octal : IButton
{
    public int Press(int input)
    {
        var result = 0;
        var multiplier = 1;
        do
        {
            result += input % 8 * multiplier;
            multiplier *= 10;
            input /= 8;
        } while (input != 0);

        return result;
    }
}

internal record Backspace() : Divide(10);