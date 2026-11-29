using System;

namespace CodeStage.AntiCheat.Utils
{
    internal class xxHash
    {
        private const uint PRIME32_1 = 2654435761;
        private const uint PRIME32_2 = 2246822519;
        private const uint PRIME32_3 = 3266489917;
        private const uint PRIME32_4 = 668265263;
        private const uint PRIME32_5 = 374761393;

        public xxHash() { }

        public static uint CalculateHash(byte[] buf, int len, uint seed) { return default; }
    }
}
