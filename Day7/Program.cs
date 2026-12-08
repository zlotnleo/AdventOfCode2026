var (matrix, locations) = ParseInput();
Solve(matrix, locations);

var part1 = GetCoordinates(matrix, "SHOVEL");
Console.WriteLine(part1);

var part2 = GetCoordinates(matrix, "X");
Console.WriteLine(part2);

return;

static void Solve(List<MatrixRow> matrix, HashSet<string> locations)
{
    var pivotRow = 0;
    foreach (var location in locations)
    {
        if (pivotRow >= matrix.Count)
        {
            break;
        }

        if (matrix[pivotRow].GetColumnValue(location) == 0)
        {
            var swapRow = matrix.FindIndex(pivotRow + 1, row => row.GetColumnValue(location) != 0);
            if (swapRow == -1)
            {
                continue;
            }

            (matrix[pivotRow], matrix[swapRow]) = (matrix[swapRow], matrix[pivotRow]);
        }

        for (var row = 0; row < matrix.Count; row++)
        {
            if (row != pivotRow)
            {
                matrix[row].EliminateWith(matrix[pivotRow], location);
            }
        }

        pivotRow++;
    }
}

static string GetCoordinates(List<MatrixRow> matrix, string location)
{
    var row = matrix.Single(row => row.Columns.Count == 1 && row.Columns.ContainsKey(location));
    var coefficient = row.GetColumnValue(location);
    var x = row.X / coefficient;
    var y = row.Y / coefficient;
    return $"{x},{y}";
}

static (List<MatrixRow>, HashSet<string>) ParseInput()
{
    var locations = new HashSet<string>();
    var matrix = new List<MatrixRow>();

    foreach (var line in File.ReadLines("input.txt"))
    {
        var split = line.Split(' ').AsSpan();
        var location = split[0];
        locations.Add(location);
        switch (split[2..])
        {
            case ["at", var coords]:
                var (x, y) = ParsePair(coords);
                matrix.Add(new(
                    new() { [location] = 1 },
                    x, y
                ));
                break;
            case [var offset, "from", var otherLocation]:
                locations.Add(otherLocation);
                var (dx, dy) = ParsePair(offset);
                matrix.Add(new(
                    new() { [location] = 1, [otherLocation] = -1 },
                    dx, dy
                ));
                break;
            case ["between", var location1, "and", var location2]:
                locations.Add(location1);
                locations.Add(location2);
                matrix.Add(new(
                    new() { [location] = 2, [location1] = -1, [location2] = -1 },
                    0, 0
                ));
                break;
        }
    }

    return (matrix, locations);
}

static (int, int) ParsePair(string coords)
{
    var span = coords.AsSpan();
    var commaIndex = span.IndexOf(',');
    return (int.Parse(span[..commaIndex]), int.Parse(span[(commaIndex + 1)..]));
}

internal class MatrixRow(Dictionary<string, int> columns, int x, int y)
{
    public Dictionary<string, int> Columns { get; } = columns;
    public int X { get; private set; } = x;
    public int Y { get; private set; } = y;

    public int GetColumnValue(string location) => Columns.GetValueOrDefault(location, 0);

    public void EliminateWith(MatrixRow pivotRow, string pivotColumn)
    {
        var currentRowPivotColumnValue = GetColumnValue(pivotColumn);
        if (currentRowPivotColumnValue == 0)
        {
            return;
        }

        var pivotValue = pivotRow.GetColumnValue(pivotColumn);
        X = X * pivotValue - pivotRow.X * currentRowPivotColumnValue;
        Y = Y * pivotValue - pivotRow.Y * currentRowPivotColumnValue;
        var gcd = Gcd(X, Y);

        foreach (var location in Columns.Keys.Union(pivotRow.Columns.Keys))
        {
            var value = GetColumnValue(location) * pivotValue - pivotRow.GetColumnValue(location) * currentRowPivotColumnValue;
            if (value != 0)
            {
                Columns[location] = value;
                gcd = Gcd(gcd, value);
            }
            else
            {
                Columns.Remove(location);
            }
        }

        if (gcd > 1)
        {
            X /= gcd;
            Y /= gcd;
            foreach (var location in Columns.Keys)
            {
                Columns[location] /= gcd;
            }
        }
    }

    private static int Gcd(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }

        return a;
    }
}