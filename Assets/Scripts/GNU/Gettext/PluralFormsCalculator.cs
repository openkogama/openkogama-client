using System;

namespace GNU.Gettext
{
    public class PluralFormsCalculator
    {
        private int nplurals;
        private PluralFormsNode plural;
        private string expression;

        public int NPlurals { get => default; }

        public PluralFormsCalculator(string expression) { }

        public long Evaluate(long n, bool traceToFile) { return default; }
        public long Evaluate(long n) { return default; }
        public static PluralFormsCalculator Make(string str) { return default; }
        public void DumpNodes(string fileName) { }
        internal void Init(int nplurals, PluralFormsNode plural) { }
    }
}
