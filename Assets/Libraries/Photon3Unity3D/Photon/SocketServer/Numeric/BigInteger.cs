using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Photon.SocketServer.Numeric
{
    internal class BigInteger
    {
        public static readonly int[] primesBelow2000;
        private uint[] data;
        public int dataLength;

        public BigInteger() { }
        public BigInteger(long value) { }
        public BigInteger(BigInteger bi) { }
        public BigInteger(byte[] inData) { }
        public BigInteger(uint[] inData) { }
        static BigInteger() { }

        public static implicit operator BigInteger(long value) { return default; }
        public static implicit operator BigInteger(int value) { return default; }
        public static BigInteger operator +(BigInteger bi1, BigInteger bi2) { return default; }
        public static BigInteger operator -(BigInteger bi1, BigInteger bi2) { return default; }
        public static BigInteger operator *(BigInteger bi1, BigInteger bi2) { return default; }
        public static BigInteger operator <<(BigInteger bi1, int shiftVal) { return default; }
        private static int shiftLeft(uint[] buffer, int shiftVal) { return default; }
        private static int shiftRight(uint[] buffer, int shiftVal) { return default; }
        public static BigInteger operator -(BigInteger bi1) { return default; }
        public static bool operator ==(BigInteger bi1, BigInteger bi2) { return default; }
        public static bool operator !=(BigInteger bi1, BigInteger bi2) { return default; }
        public override bool Equals(object o) { return default; }
        public override int GetHashCode() { return default; }
        public static bool operator >(BigInteger bi1, BigInteger bi2) { return default; }
        public static bool operator <(BigInteger bi1, BigInteger bi2) { return default; }
        public static bool operator >=(BigInteger bi1, BigInteger bi2) { return default; }
        public static bool operator <=(BigInteger bi1, BigInteger bi2) { return default; }
        private static void multiByteDivide(BigInteger bi1, BigInteger bi2, BigInteger outQuotient, BigInteger outRemainder) { }
        private static void singleByteDivide(BigInteger bi1, BigInteger bi2, BigInteger outQuotient, BigInteger outRemainder) { }
        public static BigInteger operator /(BigInteger bi1, BigInteger bi2) { return default; }
        public static BigInteger operator %(BigInteger bi1, BigInteger bi2) { return default; }
        public override string ToString() { return default; }
        public string ToString(int radix) { return default; }
        public BigInteger ModPow(BigInteger exp, BigInteger n) { return default; }
        private BigInteger BarrettReduction(BigInteger x, BigInteger n, BigInteger constant) { return default; }
        public int bitCount() { return default; }
        public byte[] GetBytes() { return default; }
    }
}
