namespace aoc_2026.Day06
{
    public class Node
    {
        private readonly List<Node> nodes = new List<Node>(4);
        private readonly HashSet<int> nodesNumbers = new HashSet<int>(4);

        public int Number { get; }
        public IReadOnlyList<Node> Nodes => nodes;

        public bool IsOrphan => nodes.Count == 0;
        public bool IsLeaf => nodes.Count == 1;
        public bool IsCorner => nodes.Count == 2;
        public bool IsBorder => nodes.Count == 3;
        public bool IsInner => nodes.Count == 4;
        public bool IsInvalid => nodes.Count > 4;

        public Node(int number)
        {
            Number = number;
        }

        public void ConnectTo(Node node)
        {
            // connect node to this
            if (nodesNumbers.Add(node.Number))
            {
                nodes.Add(node);
            }

            // connect this to node
            if (node.nodesNumbers.Add(this.Number))
            {
                node.nodes.Add(this);
            }
        }

        public override string ToString()
        {
            return $"{Number}-{String.Join(',', nodes.Select(n => n.Number))}";
        }
    }
}
