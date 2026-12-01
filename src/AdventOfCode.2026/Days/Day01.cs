using System;
using AdventOfCode.Common;

namespace AdventOfCode._2026.Days;

public class Day01(string day) : Day
{
    private readonly string _day = day;

    public override string SolvePart1()
    {
        var input = ReadInput(_day, FileType.Input);

        var numTimesAppearedById = new Dictionary<string, int>();
        foreach (var id in input)
        {
            if (numTimesAppearedById.ContainsKey(id))
            {
                numTimesAppearedById[id]++;
                continue;
            }

            numTimesAppearedById[id] = 1;
        }

        var topThreeIds = new Dictionary<string, int>(numTimesAppearedById.OrderBy(entry => entry.Value))
            .TakeLast(3)
            .Select(entry => int.Parse(entry.Key))
            .ToList();



        return (topThreeIds[0] * topThreeIds[1] * topThreeIds[2]).ToString();
    }

    public override string SolvePart2()
    {
        return "";
    }
}
