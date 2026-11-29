using System;
using System.Collections.Generic;

namespace GNU.Gettext
{
    internal static class IsoCodes
    {
        private static IDictionary<string, IsoCode> isoLanguagesByCode;
        private static IDictionary<string, IsoCode> isoLanguagesByLang;
        private static IDictionary<string, IsoCode> isoCountriesByCode;
        private static IDictionary<string, IsoCode> isoCountriesByCountry;

        public static IEnumerable<IsoCode> KnownLanguages { get => default; }
        public static IEnumerable<IsoCode> KnownCountries { get => default; }

        internal class IsoCode
        {
            private string iso;
            private string name;

            public string Iso { get => default; }
            public string Name { get => default; }

            public IsoCode(string iso, string name) { }
        }

        static IsoCodes() { }

        public static IsoCode LookupLanguageCode(string code) { return default; }
        public static IsoCode LookupCountryCode(string code) { return default; }
        public static bool IsKnownLanguageCode(string code) { return default; }
        public static bool IsKnownCountryCode(string code) { return default; }
    }
}
