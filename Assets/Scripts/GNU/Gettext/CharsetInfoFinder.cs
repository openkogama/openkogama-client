using System.Text;

using System;

namespace GNU.Gettext
{
    internal class CharsetInfoFinder : CatalogParser
    {
        private string charset;

        public string Charset { get => default; }

        public CharsetInfoFinder(string text) : base(default(string), default(Encoding)) { }

        protected override bool OnEntry(string msgid, string msgidPlural, bool hasPlural, string[] translations, string flags, string[] references, string comment, string[] autocomments, string msgctxt) { return default; }
    }
}
