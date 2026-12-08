var idCounts = File.ReadLines("input.txt")
    .Select(int.Parse)
    .CountBy(id => id)
    .OrderBy(c => c.Value)
    .ToList();

var part1 = Solve(^3..);
Console.WriteLine(part1);

var part2 = Solve(..3);
Console.WriteLine(part2);

return;

int Solve(Range range) => idCounts[range].Select(c => c.Key).Aggregate((a, id) => a * id);
