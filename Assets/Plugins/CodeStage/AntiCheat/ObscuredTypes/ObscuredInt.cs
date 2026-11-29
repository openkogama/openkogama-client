using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredInt : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredInt>, IFormattable
    {
        private static int cryptoKey;
        [SerializeField]
        private int currentCryptoKey;
        [SerializeField]
        private int hiddenValue;
        [SerializeField]
        private int fakeValue;
        [SerializeField]
        private bool inited;

        private ObscuredInt(int value) : this() { }
        static ObscuredInt() { }

        public static void SetNewCryptoKey(int newKey) { }
        public static int Encrypt(int value) { return default; }
        public static int Encrypt(int value, int key) { return default; }
        public static int Decrypt(int value) { return default; }
        public static int Decrypt(int value, int key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public int GetEncrypted() { return default; }
        public void SetEncrypted(int encrypted) { }
        public int GetDecrypted() { return default; }
        private int InternalDecrypt() { return default; }
        public static implicit operator ObscuredInt(int value) { return default; }
        public static implicit operator int(ObscuredInt value) { return default; }
        public static implicit operator ObscuredFloat(ObscuredInt value) { return default; }
        public static implicit operator ObscuredDouble(ObscuredInt value) { return default; }
        public static explicit operator ObscuredUInt(ObscuredInt value) { return default; }
        public static ObscuredInt operator ++(ObscuredInt input) { return default; }
        public static ObscuredInt operator --(ObscuredInt input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredInt obj) { return default; }
        public override int GetHashCode() { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
