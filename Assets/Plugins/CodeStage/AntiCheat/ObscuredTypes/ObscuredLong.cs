using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredLong : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredLong>, IFormattable
    {
        private static long cryptoKey;
        [SerializeField]
        private long currentCryptoKey;
        [SerializeField]
        private long hiddenValue;
        [SerializeField]
        private long fakeValue;
        [SerializeField]
        private bool inited;

        private ObscuredLong(long value) : this() { }
        static ObscuredLong() { }

        public static void SetNewCryptoKey(long newKey) { }
        public static long Encrypt(long value) { return default; }
        public static long Decrypt(long value) { return default; }
        public static long Encrypt(long value, long key) { return default; }
        public static long Decrypt(long value, long key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public long GetEncrypted() { return default; }
        public void SetEncrypted(long encrypted) { }
        public long GetDecrypted() { return default; }
        private long InternalDecrypt() { return default; }
        public static implicit operator ObscuredLong(long value) { return default; }
        public static implicit operator long(ObscuredLong value) { return default; }
        public static ObscuredLong operator ++(ObscuredLong input) { return default; }
        public static ObscuredLong operator --(ObscuredLong input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredLong obj) { return default; }
        public override int GetHashCode() { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
