using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class SupportClass
    {
        protected internal static IntegerMillisecondsDelegate IntegerMilliseconds;
        private static uint[] crcLookupTable;

        public delegate int IntegerMillisecondsDelegate();

        public class ThreadSafeRandom
        {
            private static readonly Random _r;

            static ThreadSafeRandom() { }

            public static int Next() { return default; }
        }

        static SupportClass() { }

        public static int GetTickCount() { return default; }
        public static void WriteStackTrace(Exception throwable, TextWriter stream) { }
        public static void WriteStackTrace(Exception throwable) { }
        public static string DictionaryToString(IDictionary dictionary) { return default; }
        public static string DictionaryToString(IDictionary dictionary, bool includeTypes) { return default; }
        public static string ByteArrayToString(byte[] list) { return default; }
        private static uint[] InitializeTable(uint polynomial) { return default; }
        public static uint CalculateCrc(byte[] buffer, int length) { return default; }
    }
}
