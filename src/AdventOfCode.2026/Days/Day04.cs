using System;
using AdventOfCode.Common;

namespace AdventOfCode._2026.Days;

public class Day04 : Day
{
    private readonly string _day = "04";

    public override string SolvePart1()
    {
        var input = ReadInput(_day, FileType.Input);
        var sum = 0;
        foreach (var line in input)
        {
            sum += GetPeriod(line);
        }

        return sum.ToString();
    }


    public override string SolvePart2()
    {
        var input = ReadInput(_day, FileType.Input);
        var inputPart2 = input.SelectMany(x => x).ToList();
        var inputStr = string.Join("", inputPart2);
        var period = GetPeriod(inputStr);

        return period.ToString();
    }

    private int GetPeriod(string line)
    {
        var period = 1;
        while (period < line.Length)
        {
            var result = VerifyPeriod(line, period);
            if (result)
            {
                break;
            }
            period++;
        }

        return period;
    }

    private bool VerifyPeriod(string line, int period)
    {
        for (int i = 0; i < period; i++)
        {
            var mult = 1;
            var currIndex = i + period;
            var col = line[i];
            while (currIndex < line.Length)
            {
                if (col == '?')
                {
                    col = line[currIndex];
                }
                else if (line[currIndex] != col && line[currIndex] != '?')
                {
                    return false;
                }
                mult++;
                currIndex += period;
            }
        }
        return true;
    }
}
