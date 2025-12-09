namespace AdventOfCode.Common
{
    public abstract class Day
    {
        protected static string[] ReadInput(string day, FileType fileType = FileType.Input)
        {
            var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            var file = fileType switch
            {
                FileType.Sample => "sample.txt",
                FileType.Input => "input.txt",
                _ => throw new ArgumentException("Unknown filetype")
            };

            var path = Path.Combine(projectDir, "Inputs", $"Day{day}", file);
            return File.ReadAllLines(path);
        }

        public abstract string SolvePart1();
        public abstract string SolvePart2();
    }
}
