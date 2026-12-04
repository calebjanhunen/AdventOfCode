using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using AdventOfCode.Common;
using Microsoft.VisualBasic;

namespace AdventOfCode._2026.Days;

public class Day03(string day) : Day
{
    private readonly string _day = day;

    private record Point(int X, int Y);

    public override string SolvePart1()
    {
        var input = ReadInput(_day, FileType.Sample);

        var totalSquares = 0;
        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] == '#')
                {
                    for (int k = j + 1; k < input[i].Length; k++)
                    {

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

        var input = ReadInput(_day, FileType.Input);

        var trees = new HashSet<Point>();

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] == '#')
                {
                    trees.Add(new Point(i, j));
                }
            }
        }

        var foundSquares = new HashSet<string>();

        foreach (var tree1 in trees)
        {
            foreach (var tree2 in trees)
            {
                if (tree1.X == tree2.X && tree1.Y == tree2.Y)
                {
                    continue;
                }

                //rotate point2 clockwise around point1
                var tree3 = RotateA90DegreesAroundB(tree2, tree1, "cw");

                //rotate point1 counterclockwise around point2
                var tree4 = RotateA90DegreesAroundB(tree1, tree2, "ccw");

                if (trees.Contains(tree3) && trees.Contains(tree4))
                {
                    var x1 = tree1.X;
                    var y1 = tree1.Y;
                    var x2 = tree2.X;
                    var y2 = tree2.Y;
                    var x3 = tree3.X;
                    var y3 = tree3.Y;
                    var x4 = tree4.X;
                    var y4 = tree4.Y;

                    var key = string.Join(
                        ";",
                        new[] { tree1, tree2, tree3, tree4 }
                            .OrderBy(point => point.X)
                            .ThenBy(point => point.Y)
                            .Select(point => $"{point.X},{point.Y}"));
                    foundSquares.Add(key);
                }

                var tree5 = RotateA90DegreesAroundB(tree2, tree1, "ccw");

                var tree6 = RotateA90DegreesAroundB(tree1, tree2, "cw");

                if (trees.Contains(tree5) && trees.Contains(tree6))
                {
                    var x1 = tree1.X;
                    var y1 = tree1.Y;
                    var x2 = tree2.X;
                    var y2 = tree2.Y;
                    var x3 = tree5.X;
                    var y3 = tree5.Y;
                    var x4 = tree6.X;
                    var y4 = tree6.Y;

                    var key = string.Join(
                        ";",
                        new[] { tree1, tree2, tree5, tree6 }
                            .OrderBy(point => point.X)
                            .ThenBy(point => point.Y)
                            .Select(point => $"{point.X},{point.Y}"));
                    foundSquares.Add(key);
                }
            }
        }

        return foundSquares.Count.ToString();
    }

    private Point RotateA90DegreesAroundB(Point a, Point b, string direction)
    {
        if (direction != "cw" && direction != "ccw")
        {
            throw new Exception(direction);
        }

        var dxMultiplier = direction == "ccw" ? -1 : 1;
        var dyMultiplier = direction == "cw" ? -1 : 1;

        var dx = a.X - b.X;
        var dy = a.Y - b.Y;

        // var dx3Cw = dy3;
        // var dy3Cw = -1 * dx3;

        var dxRotated = dy * dxMultiplier;
        var dyRotated = dx * dyMultiplier;


        var x = dxRotated + b.X;
        var y = dyRotated + b.Y;

        return new Point(x, y);
    }
}
