var input = File.ReadAllLines(Path.Combine(Directory.GetCurrentDirectory(), "data.txt")).Select(x => x.ToArray()).ToArray();

int part1 = 0;

for (int i = 0; i < input.Length - 1; i++)
{
    for (int j = 0; j < input[i].Length - 1; j++)
    {
        if (input[i][j] == '#')
        {
            for (int k = j + 1; k < input[i].Length; k++)
            {
                if (input[i][k] == '#')
                {
                    int d = k - j;

                    if (i + d < input.Length && input[i + d][j] == '#' && input[i + d][k] == '#')
                    {
                        part1++;
                    }
                }
            }
        }
    }
}

int part2 = part1;

for (int i = 0; i < input.Length - 1; i++)
{
    for (int j = 1; j < input[i].Length - 1; j++)
    {
        if (input[i][j] == '#')
        {
            for (int k = i + 1; k < input.Length; k++)
            {
                for (int l = j + 1; l < input[i].Length; l++)
                {
                    if (input[k][l] == '#')
                    {
                        int d = k - i;
                        int r = l - j;

                        bool ll = j - d >= 0 && i + r < input.Length && input[i + r][j - d] == '#';
                        bool lr = l - d > 0 && k + r < input.Length && input[k + r][l - d] == '#';

                        if (ll && lr)
                        {
                            part2++;
                        }
                    }
                }
            }
        }
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");
