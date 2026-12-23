using System.Text.RegularExpressions;

namespace aoc_2026.Day07.Instructions
{
    public class MoveInstruction : IInstruction
    {
        public InstructionType NodeInstructionType { get; } = InstructionType.Move;

        //Y is -2,+8 from X
        public static Regex ParsePattern { get; } = new Regex(@"([A-Z]+)\sis\s([\+-]?\d+),([\+-]?\d+)\sfrom\s([A-Z]+)", RegexOptions.Compiled);

        public int XShift { get; }
        public int YShift { get; }
        public IReadOnlyList<string> DependsOn { get; }
        public Node ParentNode { get; }
        public bool IsSolved { get; private set; }

        public MoveInstruction(Node node, int xShift, int yShift, IReadOnlyList<string> dependsOn)
        {
            ParentNode = node;
            this.XShift = xShift;
            this.YShift = yShift;
            DependsOn = dependsOn;
        }

        public (int x, int y) Solve(Node node, IReadOnlyList<Node> dependencies)
        {
            if (IsSolved)
            {
                throw new NotSupportedException();
            }

            if (dependencies.Count != 1)
            {
                throw new ArgumentException(nameof(dependencies));
            }

            IsSolved = true;

            Node start = dependencies[0];
            return (start.X + XShift, start.Y + YShift);
        }

        public (int x, int y) SolveReverted(Node node, IReadOnlyList<Node> dependencies)
        {
            if (IsSolved)
            {
                throw new NotSupportedException();
            }

            if (dependencies.Count != 1)
            {
                throw new ArgumentException(nameof(dependencies));
            }

            IsSolved = true;

            Node start = dependencies[0];
            return (start.X - XShift, start.Y - YShift);
        }

        public override string ToString()
        {
            return $"{ParentNode} is {XShift},{YShift} from {DependsOn.Single()}";
        }

        public string ToString(Dictionary<string, Node> nodes)
        {
            return $"{ParentNode} is {XShift},{YShift} from {DependsOn.Single()}{GetSolvedSign(DependsOn.Single(), nodes)}";
        }

        private static string GetSolvedSign(string node, Dictionary<string, Node> nodes)
        {
            if (!nodes.ContainsKey(node))
            {
                return "";
            }

            return nodes[node].IsSolved ? "+" : "";
        }
    }
}
