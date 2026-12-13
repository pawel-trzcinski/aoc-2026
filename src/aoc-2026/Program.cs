
using aoc_2026;
using aoc_2026.Day01;
using aoc_2026.Day02;
using aoc_2026.Day03;
using aoc_2026.Day04;
using aoc_2026.Day05;
using aoc_2026.Day06;
using aoc_2026.Day07;
using aoc_2026.Day08;
using aoc_2026.Day09;

try
{

    List<IDaySolution> solutions =
        [
        new Day01Solution(),
        new Day02Solution(),
        new Day03Solution(),
        new Day04Solution(),
        new Day05Solution(),
        new Day06Solution(),
        new Day07Solution(),
        new Day08Solution(),
        new Day09Solution()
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
