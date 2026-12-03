using System;
using System.Runtime.CompilerServices;
using AdventOfCode.Common;

namespace AdventOfCode._2026.Days;

public class Day03(string day) : Day
{
    private readonly string _day = day;

    private record Point(int X, int Y);

    public override string SolvePart1()
    {
        var input = ReadInput(_day, FileType.Sample);
        /*
        brute force:
        - loop through inputs storing the x, y coordinate of each #
        recursively go through each point

        for each #
            for each # on that row
                check if theres 2 #s underneath the first # and second # with the same distance between #1 and #2
        */
        var totalSquares = 0;
        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                // Console.WriteLine($"i, j: {i}, {j}");
                if (input[i][j] == '#')
                {
                    for (int k = j + 1; k < input[i].Length; k++)
                    {
                        // Console.WriteLine($"i, k: {i}, {k}");

                        if (input[i][k] == '#')
                        {
                            int possibleBottomY = i + (k - j);
                            if (possibleBottomY < input.Length && input[possibleBottomY][j] == '#' && input[possibleBottomY][k] == '#')
                            {
                                totalSquares++;
                            }
                        }
                    }
                }
            }
        }

        return totalSquares.ToString();
    }

    public override string SolvePart2()
    {
        return "";
    }
}
