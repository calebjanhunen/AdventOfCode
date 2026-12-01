using System;
using AdventOfCode.Common;

namespace AdventOfCode._2026.Days;

public class Day01(string day) : Day
{
    private readonly string _day = day;

    public override string SolvePart1()
    {
        var numTimesAppearedById = GetNumTimesAppearedById();

        var topThreeIds = new OrderedDictionary<string, int>(numTimesAppearedById.OrderBy(entry => entry.Value))
            .TakeLast(3)
            .Select(entry => int.Parse(entry.Key))
            .ToList();



        return (topThreeIds[0] * topThreeIds[1] * topThreeIds[2]).ToString();
    }

    public override string SolvePart2()
    {
        var numTimesAppearedById = GetNumTimesAppearedById();

        var bottomThreeIds = new OrderedDictionary<string, int>(numTimesAppearedById.OrderByDescending(entry => entry.Value))
            .TakeLast(3)
            .Select(entry => int.Parse(entry.Key))
            .ToList();



        return (bottomThreeIds[0] * bottomThreeIds[1] * bottomThreeIds[2]).ToString();
    }

    private OrderedDictionary<string, int> GetNumTimesAppearedById()
    {
        var input = ReadInput(_day, FileType.Input);

        var numTimesAppearedById = new OrderedDictionary<string, int>();
        foreach (var id in input)
        {
            if (numTimesAppearedById.ContainsKey(id))
            {
                numTimesAppearedById[id]++;
                continue;
            }

            numTimesAppearedById[id] = 1;
        }

        return numTimesAppearedById;
    }
}
