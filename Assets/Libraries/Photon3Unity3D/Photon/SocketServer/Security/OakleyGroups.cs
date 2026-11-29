using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Photon.SocketServer.Security
{
    internal static class OakleyGroups
    {
        public static readonly int Generator;
        public static readonly byte[] OakleyPrime768;
        public static readonly byte[] OakleyPrime1024;
        public static readonly byte[] OakleyPrime1536;

        static OakleyGroups() { }
    }
}
