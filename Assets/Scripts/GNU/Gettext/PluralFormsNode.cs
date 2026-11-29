using System;

namespace GNU.Gettext
{
    internal class PluralFormsNode
    {
        private PluralFormsToken token;
        private PluralFormsNode[] nodes;
        private RecursiveTracer tracer;

        public PluralFormsToken Token { get => default; }
        public PluralFormsNode[] Nodes { get => default; }
        public int NodesCount { get => default; }
        internal RecursiveTracer Tracer { get => default; set { } }

        public delegate void IterateNodesDelegate(PluralFormsNode node);

        public PluralFormsNode(PluralFormsToken token) { }

        public PluralFormsNode Node(int i) { return default; }
        public void SetNode(int i, PluralFormsNode n) { }
        public PluralFormsNode ReleaseNode(int i) { return default; }
        public long Evaluate(long n) { return default; }
        public override string ToString() { return default; }
        public static void IterateNodes(PluralFormsNode node, IterateNodesDelegate doBefore, IterateNodesDelegate doAfter) { }
    }
}
