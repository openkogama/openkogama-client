using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredULong : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredULong>, IFormattable
    {
        private static ulong cryptoKey;
        [SerializeField]
        private ulong currentCryptoKey;
        [SerializeField]
        private ulong hiddenValue;
        [SerializeField]
        private ulong fakeValue;
        [SerializeField]
        private bool inited;

        private ObscuredULong(ulong value) : this() { }
        static ObscuredULong() { }

        public static void SetNewCryptoKey(ulong newKey) { }
        public static ulong Encrypt(ulong value) { return default; }
        public static ulong Decrypt(ulong value) { return default; }
        public static ulong Encrypt(ulong value, ulong key) { return default; }
        public static ulong Decrypt(ulong value, ulong key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public ulong GetEncrypted() { return default; }
        public void SetEncrypted(ulong encrypted) { }
        public ulong GetDecrypted() { return default; }
        private ulong InternalDecrypt() { return default; }
        public static implicit operator ObscuredULong(ulong value) { return default; }
        public static implicit operator ulong(ObscuredULong value) { return default; }
        public static ObscuredULong operator ++(ObscuredULong input) { return default; }
        public static ObscuredULong operator --(ObscuredULong input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredULong obj) { return default; }
        public override int GetHashCode() { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
