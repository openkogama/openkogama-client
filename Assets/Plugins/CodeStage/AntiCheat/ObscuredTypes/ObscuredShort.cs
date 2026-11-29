using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredShort : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredShort>, IFormattable
    {
        private static short cryptoKey;
        [SerializeField]
        private short currentCryptoKey;
        [SerializeField]
        private short hiddenValue;
        [SerializeField]
        private short fakeValue;
        [SerializeField]
        private bool inited;

        private ObscuredShort(short value) : this() { }
        static ObscuredShort() { }

        public static void SetNewCryptoKey(short newKey) { }
        public static short EncryptDecrypt(short value) { return default; }
        public static short EncryptDecrypt(short value, short key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public short GetEncrypted() { return default; }
        public void SetEncrypted(short encrypted) { }
        public short GetDecrypted() { return default; }
        private short InternalDecrypt() { return default; }
        public static implicit operator ObscuredShort(short value) { return default; }
        public static implicit operator short(ObscuredShort value) { return default; }
        public static ObscuredShort operator ++(ObscuredShort input) { return default; }
        public static ObscuredShort operator --(ObscuredShort input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredShort obj) { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public override int GetHashCode() { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
