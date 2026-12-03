using System;
using AdventOfCode.Common;

namespace AdventOfCode._2026.Days;

public class Day02(string day) : Day
{
    private readonly string _day = day;

    public override string SolvePart1()
    {
        var input = ReadInput(_day, FileType.Input)[0];

        Dictionary<char, int> positionByColour = new()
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
        var input = ReadInput(_day, FileType.Input)[0];
        Dictionary<char, int> positionByColour = new()
    {
        {'r', 1},
        {'o', 2},
        {'y', 3},
        {'g', 4},
        {'b', 5},
        {'v', 6}
    };


        var countByColour = new Dictionary<char, int>();
        foreach (var colour in input)
        {
            if (countByColour.TryGetValue(colour, out int value))
            {
                countByColour[colour] = ++value;
            }
            else
            {
                countByColour[colour] = 1;
            }
        }

        var currCol = 'r';
        var totalDistance = 0;

        for (int i = 0; i < input.Length; i++)
        {
            var bestDistance = 0;
            var nextCol = ' ';
            foreach (var pair in countByColour)
            {
                var currDistance = GetDistanceFromAToB(positionByColour[currCol], positionByColour[pair.Key]);
                if (currDistance > bestDistance && pair.Value > 0)
                {
                    // Console.WriteLine($"{currCol} -> {pair.Key}: {currDistance}");
                    bestDistance = currDistance;
                    nextCol = pair.Key;
                }

            }
            countByColour[nextCol] = countByColour[nextCol] - 1;
            totalDistance += bestDistance;
            currCol = nextCol;
            // Console.WriteLine($"Winning colour: {nextCol}, {totalDistance}");
        }

        return totalDistance.ToString();
    }

    private int GetDistanceFromAToB(int aPos, int bPos)
    {
        if (bPos == aPos)
        {
            return 6;
        }
        else if (bPos > aPos)
        {
            return bPos - aPos;
        }
        else
        {
            return 6 - aPos + bPos;
        }
    }
}
