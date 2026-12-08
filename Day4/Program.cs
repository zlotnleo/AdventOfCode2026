var barcodes = File.ReadAllLines("input.txt");

var part1 = barcodes.Sum(GetShortestInstruction);
Console.WriteLine(part1);

var part2 = GetShortestInstruction(string.Concat(barcodes));
Console.WriteLine(part2);

return;

static int GetShortestInstruction(string barcode) =>
    Enumerable.Sequence(1, barcode.Length - 1, 1).FirstOrDefault(length =>
        Enumerable.Range(0, length).All(offset =>
        {
            char? first = null;
            return Enumerable.Sequence(offset, barcode.Length - 1, length)
                .All(i => barcode[i] == '?' || barcode[i] == (first ??= barcode[i]));
        }), barcode.Length);