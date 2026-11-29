using System;
using System.IO;
using System.Text;

namespace GNU.Gettext
{
    public abstract class CatalogParser
    {
        internal static readonly string[] LineSplitStrings;

        public string NewLine { get; private set; }

        public CatalogParser(string text, Encoding encoding) { }
        static CatalogParser() { }

        private static string GetNewLine(string text, Encoding encoding) { return default; }
        private static bool ReadParam(string input, string pattern, out string output) { output = default; return default; }
        private string ParseMessage(ref string line, ref string dummy, StringReader sr) { return default; }
        public bool Parse(string text) { return default; }
        protected abstract bool OnEntry(string msgid, string msgidPlural, bool hasPlural, string[] translations, string flags, string[] references, string comment, string[] autocomments, string msgctxt);
        protected virtual bool OnDeletedEntry(string[] deletedLines, string flags, string[] references, string comment, string[] autocomments) { return default; }
    }
}
