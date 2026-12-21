namespace aoc_2026
{
    public interface IDaySolution
    {
        string Name { get; }
        void Solve();
        Task SolveAsync();
    }
}
