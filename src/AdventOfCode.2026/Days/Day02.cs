using System;
using AdventOfCode.Common;

namespace AdventOfCode._2026.Days;

public class Day02(string day) : Day
{
    private readonly string _day = day;

    public override string SolvePart1()
    {
        var input = ReadInput(_day, FileType.Input)[0];

        var positionByColour = new Dictionary<char, int>
        {
            {'r', 1},
            {'o', 2},
            {'y', 3},
            {'g', 4},
            {'b', 5},
            {'v', 6}
        };

        var currentColour = 'r';
        var totalDistance = 0;
        foreach (var nextColour in input)
        {
            var nextColourPos = positionByColour[nextColour];
            var currColourPos = positionByColour[currentColour];
            if (nextColourPos == currColourPos)
            {
                totalDistance += positionByColour.Count;
            }
            else if (nextColourPos > currColourPos)
            {
                totalDistance += nextColourPos - currColourPos;
            }
            else
            {
                totalDistance += positionByColour.Count - currColourPos + nextColourPos;
            }
            currentColour = nextColour;
        }

        return totalDistance.ToString();
    }

    public override string SolvePart2()
    {
        return "";
    }
}
