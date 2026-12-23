using System.Text.RegularExpressions;

namespace aoc_2026.Day07.Instructions
{
    public class EmptyInstruction : IInstruction
    {
        public InstructionType NodeInstructionType { get; } = InstructionType.Empty;

        //A is at +10606,-13707
        //A is at 10606,-13707
        public static Regex ParsePattern { get; } = new Regex(@"([A-Z]+)\sis\sat\s([\+-]?\d+),([\+-]?\d+)", RegexOptions.Compiled);

        public IReadOnlyList<string> DependsOn { get; } = new List<string>();

        public Node ParentNode { get; }
        public bool IsSolved { get; private set; }

        private readonly int x;
        private readonly int y;

        public EmptyInstruction(Node node, int x, int y)
        {
            this.ParentNode = node;
            this.x = x;
            this.y = y;
            IsSolved = true;
        }

        public (int x, int y) Solve(Node node, IReadOnlyList<Node> dependencies)
        {
            return (x, y);
        }

        public (int x, int y) SolveReverted(Node node, IReadOnlyList<Node> dependencies)
        {
            return (x, y);
        }

        public override string ToString()
        {
            return $"{ParentNode} is at {x},{y}";
        }

        public string ToString(Dictionary<string, Node> nodes)
        {
            return ToString();
        }
    }
}
