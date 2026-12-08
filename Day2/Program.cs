const string positions = "_oygbivr"; // r = 6 instead of 0
var program = File.ReadAllText("input.txt").Select(c => positions.IndexOf(c)).ToList();

Console.WriteLine(Solve(program, false));
Console.WriteLine(Solve(program, true));

return;

static int Solve(List<int> program, bool isPart2)
{
    if (isPart2)
    {
        program = [.. program.OrderByDescending(c => c)];
    }

    var distance = program[0];
    for (var i = 1; i < program.Count; i++)
    {
        distance += (program[i] - program[i - 1] + 5) % 6 + 1;
    }

    return distance;
}
