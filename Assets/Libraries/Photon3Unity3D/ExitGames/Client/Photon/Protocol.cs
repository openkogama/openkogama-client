using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class Protocol
    {
        internal static readonly Dictionary<System.Type, CustomType> TypeDict;
        internal static readonly Dictionary<byte, CustomType> CodeDict;
        private static readonly float[] memFloatBlock;
        private static readonly byte[] memDeserialize;

        static Protocol() { }

        public static void Serialize(short value, byte[] target, ref int targetOffset) { }
        public static void Serialize(int value, byte[] target, ref int targetOffset) { }
        public static void Deserialize(out int value, byte[] source, ref int offset) { value = default; }
        public static void Deserialize(out short value, byte[] source, ref int offset) { value = default; }
    }
}
