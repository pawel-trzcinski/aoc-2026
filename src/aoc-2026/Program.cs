using aoc_2026;

try
{

    List<IDaySolution> solutions =
        [
        //aoc_2026.Day01.new Day01Solution(),
        //aoc_2026.Day02.new Day02Solution(),
        //aoc_2026.Day03.new Day03Solution(),
        //aoc_2026.Day04.new Day04Solution(),
        //aoc_2026.Day05.new Day05Solution(),
        //aoc_2026.Day06.new Day06Solution(),
        //aoc_2026.Day07.new Day07Solution(),
        //aoc_2026.Day08.new Day08Solution(),
        //aoc_2026.Day09.new Day09Solution(),
        new aoc_2026.Day10.Day10Solution()
        ];

    foreach (IDaySolution solution in solutions)
    {
        Console.WriteLine($"============ {solution.Name} ============");
        solution.Solve();
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
Console.WriteLine("Press any key to exit...");
Console.ReadKey();
