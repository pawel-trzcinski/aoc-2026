namespace aoc_2026.Day11.Instructions
{
    public class AddingInstruction : Instruction
    {
        protected override long ExecuteInstruction(long acc)
        {
            return acc + Number;
        }
    }
}
