using System.Text.RegularExpressions;

var input = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "data.txt"));

Regex cmdPattern = new (@"\[(.*?)\]");

var cmdAppend = new Regex(@"^(\d)$");
var cmdMultiply = new Regex(@"^\*(\d)$");
var cmdDivide = new Regex(@"^/(\d)$");
var cmdReplace = new Regex(@"^(\d)->(\d)$");
var cmdOctal = new Regex(@"^oct$");
var cmdBksp = new Regex(@"^bksp$");

var cmds = Regex.Matches(input, @"\[(.*?)\]").Select(x => x.Groups[1].Value).ToArray();

Console.WriteLine($"Part 1: {PressButtons(3)}");
Console.WriteLine($"Part 2: {PressButtons()}");

int PressButtons(int? max = null)
{
    HashSet<int> nums = [0];
    List<int> domain = [0];

    for (int i = 1; domain.Count > 0 && (max is null || i <= max); i++)
    {
        List<int> next = [];

        foreach (int val in domain)
        {
            for (int j = 0; j < cmds.Length; j++)
            {
                int v = RunCmd(cmds[j], val);

                if (v.ToString().Length > 4)
                {
                    continue;
                }

                if (nums.Add(v))
                {
                    next.Add(v);
                }
            }
        }

        domain = next;
    }

    return nums.Sum();
}

int RunCmd(string cmd, int val)
{
    if (cmdAppend.IsMatch(cmd))
    {
        return int.Parse($"{val}{cmdAppend.Matches(cmd)[0].Groups[1].Value}");
    }

    else if (cmdMultiply.IsMatch(cmd))
    {
        return val * int.Parse(cmdMultiply.Matches(cmd)[0].Groups[1].Value);
    }

    else if (cmdDivide.IsMatch(cmd))
    {
        return val / int.Parse(cmdDivide.Matches(cmd)[0].Groups[1].Value);
    }

    else if (cmdReplace.IsMatch(cmd))
    {
        return int.Parse(val.ToString().Replace(cmdReplace.Matches(cmd)[0].Groups[1].Value, cmdReplace.Matches(cmd)[0].Groups[2].Value));
    }

    else if (cmdOctal.IsMatch(cmd))
    {
        return int.Parse(Convert.ToString(val, 8));
    }

    else if (cmdBksp.IsMatch(cmd))
    {
        var v = val.ToString();

        return v.Length > 1 ? int.Parse(v[..^1]) : 0;
    }

    else throw new InvalidOperationException();
}
