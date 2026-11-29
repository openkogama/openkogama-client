using System;
using CodeStage.AntiCheat.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredDouble : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredDouble>, IFormattable
    {
        private static long cryptoKey;
        [SerializeField]
        private long currentCryptoKey;
        [SerializeField]
        private ACTkByte8 hiddenValue;
        [FormerlySerializedAs("hiddenValue")]
        [SerializeField]
        private byte[] hiddenValueOld;
        [SerializeField]
        private double fakeValue;
        [SerializeField]
        private bool inited;

        private struct DoubleLongBytesUnion
        {
            public double d;
            public long l;
            public ACTkByte8 b8;
        }

        private ObscuredDouble(ACTkByte8 value) : this() { }
        static ObscuredDouble() { }

        public static void SetNewCryptoKey(long newKey) { }
        public static long Encrypt(double value) { return default; }
        public static long Encrypt(double value, long key) { return default; }
        private static ACTkByte8 InternalEncrypt(double value) { return default; }
        private static ACTkByte8 InternalEncrypt(double value, long key) { return default; }
        public static double Decrypt(long value) { return default; }
        public static double Decrypt(long value, long key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public long GetEncrypted() { return default; }
        public void SetEncrypted(long encrypted) { }
        public double GetDecrypted() { return default; }
        private double InternalDecrypt() { return default; }
        public static implicit operator ObscuredDouble(double value) { return default; }
        public static implicit operator double(ObscuredDouble value) { return default; }
        public static ObscuredDouble operator ++(ObscuredDouble input) { return default; }
        public static ObscuredDouble operator --(ObscuredDouble input) { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredDouble obj) { return default; }
        public override int GetHashCode() { return default; }
    }
}
