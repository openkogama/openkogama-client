using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;

namespace MV.WorldObject.Security
{
    public static class SecurityHelper
    {
        private static readonly byte[] SALT;
        private static readonly byte[] key;
        private static readonly byte[] iv;
        private static readonly Rfc2898DeriveBytes keyGenerator;

        static SecurityHelper() { }

        public static string Encrypt(string inputText) { return default; }
        public static string Decrypt(string inputText) { return default; }
    }
}
