using System;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredByte : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredByte>, IFormattable
    {
        private static byte cryptoKey;
        private byte currentCryptoKey;
        private byte hiddenValue;
        private byte fakeValue;
        private bool inited;

        private ObscuredByte(byte value) : this() { }
        static ObscuredByte() { }

        public static void SetNewCryptoKey(byte newKey) { }
        public static byte EncryptDecrypt(byte value) { return default; }
        public static byte EncryptDecrypt(byte value, byte key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public byte GetEncrypted() { return default; }
        public void SetEncrypted(byte encrypted) { }
        public byte GetDecrypted() { return default; }
        private byte InternalDecrypt() { return default; }
        public static implicit operator ObscuredByte(byte value) { return default; }
        public static implicit operator byte(ObscuredByte value) { return default; }
        public static ObscuredByte operator ++(ObscuredByte input) { return default; }
        public static ObscuredByte operator --(ObscuredByte input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredByte obj) { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public override int GetHashCode() { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
