
using aoc_2026;
using aoc_2026.Day01;
using aoc_2026.Day02;

try
{

    List<IDaySolution> solutions =
        [
        new Day01Solution(),
        new Day02Solution()
        ];

    foreach (IDaySolution solution in solutions)
    {
        Console.WriteLine($"============ {solution.Name} ============");
        solution.Solve();
    }
}
catch(Exception ex)
{
    Console.WriteLine(ex);
}
Console.WriteLine("Press any key to exit...");
Console.ReadKey();
