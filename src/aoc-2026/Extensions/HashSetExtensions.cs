namespace aoc_2026.Extensions
{
    public static class HashSetExtensions
    {
        public static void AddMany<T>(this HashSet<T> set, IEnumerable<T> items)
        {
            foreach(T item in items)
            {
                set.Add(item);
            }
        }
    }
}
