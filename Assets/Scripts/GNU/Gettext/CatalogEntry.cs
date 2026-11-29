using System;
using System.Collections.Generic;

namespace GNU.Gettext
{
    public class CatalogEntry
    {
        private string str;
        private string plural;
        private bool hasPlural;
        private List<string> translations;
        private List<string> references;
        private List<string> autocomments;
        private bool isFuzzy;
        private bool isModified;
        private bool isAutomatic;
        private bool hasBadTokens;
        private string moreFlags;
        private string comment;
        private Validity validity;
        private string errorString;
        private string context;
        private Catalog owner;

        public string String { get => default; }
        public bool HasPlural { get => default; }
        public string PluralString { get => default; }
        public int NumberOfTranslations { get => default; }
        public int TranslationsCount { get => default; }
        public string Context { get => default; set { } }
        public bool HasContext { get => default; }
        public string Key { get => default; }
        public string[] References { get => default; }
        public string Comment { get => default; set { } }
        public string[] AutoComments { get => default; }
        public bool HasComment { get => default; }
        public string Flags { get => default; set { } }
        public bool IsFuzzy { get => default; set { } }
        public bool IsTranslated { get => default; }
        public bool IsModified { get => default; set { } }
        public bool IsAutomatic { get => default; set { } }
        public Validity DataValidity { get => default; set { } }
        public string ErrorString { get => default; set { } }
        public string LocaleCode { get => default; }

        public enum Validity
        {
            Unknown = 0,
            Invalid = 1,
            Valid = 2
        }

        public CatalogEntry(Catalog owner, string str, string plural) { }
        public CatalogEntry(Catalog owner, CatalogEntry dt) { }

        public string GetTranslation(int index) { return default; }
        public static string MakeKey(string msgid, string context) { return default; }
        public void AddReference(string reference) { }
        public void ClearReferences() { }
        public bool RemoveReferenceTo(string fileNamePrefix) { return default; }
        public void RemoveReference(string reference) { }
        public void SetString(string str) { }
        public void SetPluralString(string plural) { }
        public void SetTranslation(string translation, int index) { }
        public void SetTranslations(string[] translations) { }
        public bool IsInFormat(string format) { return default; }
        public void AddAutoComment(string comment, bool ifNotExists) { }
        public void AddAutoComment(string comment) { }
        public void ClearAutoComments() { }
        private void MarkOwnerDirty() { }
    }
}
