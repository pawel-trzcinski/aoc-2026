using aoc_2026;

try
{

    List<IDaySolution> solutions =
        [
        //new aoc_2026.Day01.Day01Solution(),
        //new aoc_2026.Day02.Day02Solution(),
        //new aoc_2026.Day03.Day03Solution(),
        //new aoc_2026.Day04.Day04Solution(),
        //new aoc_2026.Day05.Day05Solution(),
        //new aoc_2026.Day06.Day06Solution(),
        new aoc_2026.Day07.Day07Solution(),
        //new aoc_2026.Day08.Day08Solution(),
        //new aoc_2026.Day09.Day09Solution(),
        //new aoc_2026.Day10.Day10Solution(),
        //new aoc_2026.Day11.Day11Solution()
        //new aoc_2026.Day12.Day12Solution()
        ];

    foreach (IDaySolution solution in solutions)
    {
        Console.WriteLine($"============ {solution.Name} ============");
        await solution.SolveAsync();
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
Console.WriteLine("Press any key to exit...");
Console.ReadKey();
