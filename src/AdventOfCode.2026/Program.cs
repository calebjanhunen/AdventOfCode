using AdventOfCode._2026.Days;
using AdventOfCode.Common;

namespace AdventOfCode._2026;

public class Program
{
    public static void Main(string[] args)
    {
        var dayNumber = int.Parse(args[0]);

        dynamic dayClass = dayNumber switch
        {
            1 => new Day01("01"),
            2 => new Day02("02"),
            3 => new Day03("03"),
            4 => new Day04(),
            5 => new Day05("05"),
            _ => throw new ArgumentException($"Day {dayNumber} is not implemented")
        };

        Console.WriteLine($"Day {dayNumber} part 1: {dayClass.SolvePart1()}");
        Console.WriteLine($"Day {dayNumber} part 2: {dayClass.SolvePart2()}");
    }
}
