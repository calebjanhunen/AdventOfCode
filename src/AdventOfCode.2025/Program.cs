using AdventOfCode._2025.Days;

namespace AdventOfCode._2025
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var dayNumber = int.Parse(args[0]);

            var dayClass = dayNumber switch
            {
                9 => new Day09("09"),
                _ => throw new ArgumentException($"Day {dayNumber} is not implemented")
            };

            Console.WriteLine($"Day {dayNumber} part 1: {dayClass.SolvePart1()}");
            Console.WriteLine($"Day {dayNumber} part 2: {dayClass.SolvePart2()}");
        }
    }
}
