using System;
using CodeStage.AntiCheat.Common;
using UnityEngine.Serialization;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredDecimal : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredDecimal>, IFormattable
    {
        private static long cryptoKey;
        private long currentCryptoKey;
        [FormerlySerializedAs("hiddenValue")]
        private byte[] hiddenValueOld;
        private ACTkByte16 hiddenValue;
        private decimal fakeValue;
        private bool inited;

        private struct DecimalLongBytesUnion
        {
            public decimal d;
            public long l1;
            public long l2;
            public ACTkByte16 b16;
        }

        private ObscuredDecimal(ACTkByte16 value) : this() { }
        static ObscuredDecimal() { }

        public static void SetNewCryptoKey(long newKey) { }
        public static decimal Encrypt(decimal value) { return default; }
        public static decimal Encrypt(decimal value, long key) { return default; }
        private static ACTkByte16 InternalEncrypt(decimal value) { return default; }
        private static ACTkByte16 InternalEncrypt(decimal value, long key) { return default; }
        public static decimal Decrypt(decimal value) { return default; }
        public static decimal Decrypt(decimal value, long key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public decimal GetEncrypted() { return default; }
        public void SetEncrypted(decimal encrypted) { }
        public decimal GetDecrypted() { return default; }
        private decimal InternalDecrypt() { return default; }
        public static implicit operator ObscuredDecimal(decimal value) { return default; }
        public static implicit operator decimal(ObscuredDecimal value) { return default; }
        public static explicit operator ObscuredDecimal(ObscuredFloat f) { return default; }
        public static ObscuredDecimal operator ++(ObscuredDecimal input) { return default; }
        public static ObscuredDecimal operator --(ObscuredDecimal input) { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredDecimal obj) { return default; }
        public override int GetHashCode() { return default; }
    }
}
