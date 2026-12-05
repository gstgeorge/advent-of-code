var input1 = File.ReadAllLines(Path.Combine(Directory.GetCurrentDirectory(), "data.txt"));
var input2 = string.Concat(input1);

int part1 = 0;
int part2 = 0;

foreach (var line in input1)
{
    for (int i = 1; i <= line.Length; i++)
    {
        if (CheckInstructionCount(line, i))
        {
            part1 += i;
            break;
        }
    }
}

for (int i = 1; i <= input2.Length; i++)
{
    if (CheckInstructionCount(input2, i))
    {
        part2 = i;
        break;
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");

static bool CheckInstructionCount(string s, int n)
{
    var instn = new char[n];

    for (int i = 0; i < s.Length; i++)
    {
        if (s[i] == '?')
        {
            continue;
        }

        int j = i % n;

        if (instn[j] == '\0')
        {
            instn[j] = s[i];
        }

        else if (instn[j] != s[i])
        {
            return false;
        }
    }

    return true;
}
