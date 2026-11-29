using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    internal static class PhotonCodes
    {
        internal static byte ClientKey;
        internal static byte ModeKey;
        internal static byte ServerKey;
        internal static byte InitEncryption;
        internal static byte Ping;

        static PhotonCodes() { }
    }
}
