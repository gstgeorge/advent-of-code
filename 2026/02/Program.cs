string input = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "data.txt")).ToUpper();

int n = Enum.GetValues<Waypoint>().Length;

var waypoints = $"R{input}"
    .Select(x => Enum.TryParse(x.ToString(), out Waypoint w) ? (Waypoint?)w : null)
    .OfType<Waypoint>()
    .ToArray();

var waypointsSorted = waypoints
    .Where(x => x != Waypoint.R)
    .OrderByDescending(x => x)
    .ToList();

waypointsSorted.InsertRange(0, waypoints.Where(x => x == Waypoint.R));

int part1 = 0;
int part2 = 0;

for (int i = 0; i < waypoints.Length - 1; i++)
{
    part1 += GetDistance(waypoints[i], waypoints[i + 1]);
    part2 += GetDistance(waypointsSorted[i], waypointsSorted[i + 1]);
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");

int GetDistance(Waypoint start, Waypoint end)
{
    return start == end ? n : (end - start + n) % n;
}

enum Waypoint
{
    R , O, Y, G, B, V
}
