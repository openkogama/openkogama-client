using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredUInt : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredUInt>, IFormattable
    {
        private static uint cryptoKey;
        [SerializeField]
        private uint currentCryptoKey;
        [SerializeField]
        private uint hiddenValue;
        [SerializeField]
        private uint fakeValue;
        [SerializeField]
        private bool inited;

        private ObscuredUInt(uint value) : this() { }
        static ObscuredUInt() { }

        public static void SetNewCryptoKey(uint newKey) { }
        public static uint Encrypt(uint value) { return default; }
        public static uint Decrypt(uint value) { return default; }
        public static uint Encrypt(uint value, uint key) { return default; }
        public static uint Decrypt(uint value, uint key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public uint GetEncrypted() { return default; }
        public void SetEncrypted(uint encrypted) { }
        public uint GetDecrypted() { return default; }
        private uint InternalDecrypt() { return default; }
        public static implicit operator ObscuredUInt(uint value) { return default; }
        public static implicit operator uint(ObscuredUInt value) { return default; }
        public static explicit operator ObscuredInt(ObscuredUInt value) { return default; }
        public static ObscuredUInt operator ++(ObscuredUInt input) { return default; }
        public static ObscuredUInt operator --(ObscuredUInt input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredUInt obj) { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public override int GetHashCode() { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
