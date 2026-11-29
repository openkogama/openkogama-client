using System;

namespace GNU.Gettext
{
    internal class PluralFormsParser
    {
        private PluralFormsScanner scanner;

        private PluralFormsToken Token { get => default; }

        public PluralFormsParser(PluralFormsScanner scanner) { }

        public bool Parse(PluralFormsCalculator calculator) { return default; }
        private PluralFormsNode ParsePlural() { return default; }
        private bool NextToken() { return default; }
        private PluralFormsNode Expression() { return default; }
        private PluralFormsNode LogicalOrExpression() { return default; }
        private PluralFormsNode LogicalAndExpression() { return default; }
        private PluralFormsNode EqualityExpression() { return default; }
        private PluralFormsNode MultiplicativeExpression() { return default; }
        private PluralFormsNode RelationalExpression() { return default; }
        private PluralFormsNode PmExpression() { return default; }
    }
}
