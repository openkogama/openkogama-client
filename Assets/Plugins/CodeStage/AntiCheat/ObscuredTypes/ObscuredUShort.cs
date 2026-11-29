using System;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredUShort : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredUShort>, IFormattable
    {
        private static ushort cryptoKey;
        private ushort currentCryptoKey;
        private ushort hiddenValue;
        private ushort fakeValue;
        private bool inited;

        private ObscuredUShort(ushort value) : this() { }
        static ObscuredUShort() { }

        public static void SetNewCryptoKey(ushort newKey) { }
        public static ushort EncryptDecrypt(ushort value) { return default; }
        public static ushort EncryptDecrypt(ushort value, ushort key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public ushort GetEncrypted() { return default; }
        public void SetEncrypted(ushort encrypted) { }
        public ushort GetDecrypted() { return default; }
        private ushort InternalDecrypt() { return default; }
        public static implicit operator ObscuredUShort(ushort value) { return default; }
        public static implicit operator ushort(ObscuredUShort value) { return default; }
        public static ObscuredUShort operator ++(ObscuredUShort input) { return default; }
        public static ObscuredUShort operator --(ObscuredUShort input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredUShort obj) { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public override int GetHashCode() { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
