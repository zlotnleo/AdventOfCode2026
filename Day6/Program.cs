var graph = ParseInput();
var (d1, d2, len) = GetDistancesFromTwoAdjacentCornersAndSideLength(graph);

var part1 = Part1(d1, d2, len);
Console.WriteLine(part1);

var part2 = Part2(d1, d2);
Console.WriteLine(part2);

return;

static int Part1(
    Dictionary<int, int> distancesFromFirstCorner,
    Dictionary<int, int> distancesFromSecondCorner,
    int sideLength
) => distancesFromFirstCorner.Single(kvp =>
    kvp.Value == sideLength && distancesFromSecondCorner[kvp.Key] == sideLength
).Key;

static string Part2(Dictionary<int, int> distancesFromFirstCorner, Dictionary<int, int> distancesFromSecondCorner)
{
    List<(int X, int Y, int D1, int D2)> knownNodes =
    [
        (47, 30, distancesFromFirstCorner[1], distancesFromSecondCorner[1]),
        (29, 59, distancesFromFirstCorner[2], distancesFromSecondCorner[2]),
        (56, 35, distancesFromFirstCorner[3], distancesFromSecondCorner[3]),
    ];

    for (var transform = TransformFlags.None; transform <= TransformFlags.All; transform++)
    {
        var offsets = knownNodes.Select(n =>
        {
            var (x, y) = FromDistancesToTransformedCartesian(n.D1, n.D2, transform);
            return (X: n.X - x, Y: n.Y - y);
        }).ToList();

        var isConsistent = offsets[0] == offsets[1] && offsets[1] == offsets[2];
        if (isConsistent)
        {
            var d1 = distancesFromFirstCorner[2026];
            var d2 = distancesFromSecondCorner[2026];
            var (x, y) = FromDistancesToTransformedCartesian(d1, d2, transform);
            x += offsets[0].X;
            y += offsets[0].Y;
            return $"{x},{y}";
        }
    }

    throw new Exception("No Solution");
}

static (Dictionary<int, int>, Dictionary<int, int>, int) GetDistancesFromTwoAdjacentCornersAndSideLength(
    Dictionary<int, List<int>> graph)
{
    var corners = graph.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).ToList();
    var distancesFromFirstCorner = GetDistancesFrom(graph, corners[0]);

    var (adjacentCorner, sideLength) = corners.Skip(1)
        .Select(corner => (corner, Distance: distancesFromFirstCorner[corner]))
        .MinBy(t => t.Distance);

    var distancesFromAdjacentCorner = GetDistancesFrom(graph, adjacentCorner);
    return (distancesFromFirstCorner, distancesFromAdjacentCorner, sideLength);
}

static Dictionary<int, int> GetDistancesFrom(Dictionary<int, List<int>> graph, int startNode)
{
    var distances = new Dictionary<int, int> { [startNode] = 0 };
    var queue = new Queue<int>();
    queue.Enqueue(startNode);
    while (queue.TryDequeue(out var node))
    {
        var nextDistance = distances[node] + 1;
        foreach (var neighbour in graph[node])
        {
            if (distances.TryAdd(neighbour, nextDistance))
            {
                queue.Enqueue(neighbour);
            }
        }
    }

    return distances;
}

static Dictionary<int, List<int>> ParseInput()
{
    var graph = new Dictionary<int, List<int>>();
    foreach (var line in File.ReadLines("input.txt"))
    {
        var span = line.AsSpan();
        var dashIndex = span.IndexOf('-');

        var v1 = int.Parse(span[..dashIndex]);
        if (!graph.TryGetValue(v1, out var v1Neighbours))
        {
            v1Neighbours = graph[v1] = new(4);
        }

        var inputNeighbours = span[(dashIndex + 1)..];
        foreach (var neighbourRange in inputNeighbours.Split(','))
        {
            var v2 = int.Parse(inputNeighbours[neighbourRange]);
            v1Neighbours.Add(v2);

            if (!graph.TryGetValue(v2, out var v2Neighbours))
            {
                v2Neighbours = graph[v2] = new(4);
            }

            v2Neighbours.Add(v1);
        }
    }

    return graph;
}

static (int, int) FromDistancesToTransformedCartesian(int d1, int d2, TransformFlags transform)
{
    var x = (d1 - d2) / 2;
    var y = (d1 + d2) / 2;
    if ((transform & TransformFlags.Transpose) != 0)
    {
        (x, y) = (y, x);
    }

    if ((transform & TransformFlags.FlipX) != 0)
    {
        x = -x;
    }

    if ((transform & TransformFlags.FlipY) != 0)
    {
        y = -y;
    }

    return (x, y);
}

[Flags]
internal enum TransformFlags
{
    None = 0,
    Transpose = 1 << 0,
    FlipX = 1 << 1,
    FlipY = 1 << 2,
    All = Transpose | FlipX | FlipY
}