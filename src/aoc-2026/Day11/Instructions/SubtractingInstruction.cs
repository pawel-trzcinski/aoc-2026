namespace aoc_2026.Day11.Instructions
{
    public class SubtractingInstruction : Instruction
    {
        protected override long ExecuteInstruction(long acc)
        {
            return Number - acc;
        }
    }
}
