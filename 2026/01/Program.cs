var input = File.ReadAllLines(Path.Combine(Directory.GetCurrentDirectory(), "data.txt"));

var numbers = input
    .Select(x => int.TryParse(x, out int y) ? (int?)y : null)
    .OfType<int>()
    .GroupBy(x => x);

var part1 = numbers
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a, x) => a * x);

var part2 = numbers
    .OrderBy(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a, x) => a * x);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");
