using System;

namespace GNU.Gettext
{
    public static class StringEscaping
    {
        public enum EscapeMode
        {
            None = 0,
            CSharp = 1,
            CSharpVerbatim = 2,
            Xml = 3
        }

        public static string ToGettextFormat(string text) { return default; }
        public static string FromGettextFormat(string text) { return default; }
        public static string UnEscape(EscapeMode mode, string text) { return default; }
        private static string FromCSharpVerbatimFormat(string text) { return default; }
        private static string FromXml(string text) { return default; }
        private static string FromCSharpFormat(string text) { return default; }
    }
}
