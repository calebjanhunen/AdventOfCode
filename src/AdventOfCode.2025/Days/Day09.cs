using AdventOfCode.Common;

namespace AdventOfCode._2025.Days
{
    internal record Point
    {
        public long X { get; init; }
        public long Y { get; init; }
    }

    internal class Day09(string day) : Day
    {
        private readonly string _day = day;

        public override string SolvePart1()
        {
            var input = ReadInput(_day, FileType.Input);

            var points = ParseCoordinates(input);

            long maxArea = 0;
            foreach (var point1 in points)
            {
                foreach (var point2 in points)
                {
                    var area = GetArea(point1, point2);
                    if (area > maxArea)
                    {
                        maxArea = area;
                    }
                }
            }

            return maxArea.ToString();
        }

        public override string SolvePart2()
        {
            throw new NotImplementedException();
        }

        private static List<Point> ParseCoordinates(string[] coordinates)
        {
            List<Point> result = [];
            foreach (var coordinate in coordinates)
            {
                var point = coordinate.Split(",").Select(p => long.Parse(p.Trim())).ToArray();
                result.Add(new Point
                {
                    X = point[0],
                    Y = point[1]
                });

            }

            return result;
        }

        private static long GetArea(Point point1, Point point2)
        {
            return (Math.Abs(point1.X - point2.X) + 1) * (Math.Abs(point1.Y - point2.Y) + 1);
        }
    }
}
