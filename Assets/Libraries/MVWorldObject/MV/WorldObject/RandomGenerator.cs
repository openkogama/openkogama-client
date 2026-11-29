using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class RandomGenerator
    {
        private static readonly ushort[] randomNumbers;
        private uint seed;
        private uint step;
        private uint round;

        public RandomGenerator(uint seed, uint step, uint round) { }
        static RandomGenerator() { }

        public int Range(int min, int max) { return default; }
        public int GetNewRandom() { return default; }
        private uint IncrementRandomIndex() { return default; }
        public override string ToString() { return default; }
    }
}
