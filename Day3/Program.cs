using System.Collections.Frozen;

var trees = File.ReadAllLines("input.txt")
    .SelectMany((line, y) => line.Index()
        .Where(t => t.Item == '#')
        .Select(t => (X: t.Index, Y: y))
    ).ToFrozenSet();
var span = trees.Items.AsSpan();

var part1 = 0;
var part2 = 0;

for (var i = 0; i < span.Length - 1; i++)
{
    var (x1, y1) = span[i];
    foreach (var (x2, y2) in span[(i + 1)..])
    {
        var sum = x1 + y1 + x2 + y2;
        var otherCornersHaveIntegerCoordinates = sum % 2 == 0;
        if (!otherCornersHaveIntegerCoordinates)
        {
            continue;
        }

        var halfSum = sum / 2;
        var p3 = (halfSum - y1, halfSum - x2);
        var p4 = (halfSum - y2, halfSum - x1);
        var isSquare = trees.Contains(p3) && trees.Contains(p4);
        if (isSquare)
        {
            var isGridAligned = Math.Abs(x1 - x2) == Math.Abs(y1 - y2);
            if (isGridAligned)
            {
                part1++;
            }

            part2++;
        }
    }
}

part1 /= 2;
part2 /= 2;

Console.WriteLine(part1);
Console.WriteLine(part2);