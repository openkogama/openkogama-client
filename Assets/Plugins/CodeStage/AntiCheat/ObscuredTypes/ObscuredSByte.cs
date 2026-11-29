using System;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredSByte : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredSByte>, IFormattable
    {
        private static sbyte cryptoKey;
        private sbyte currentCryptoKey;
        private sbyte hiddenValue;
        private sbyte fakeValue;
        private bool inited;

        private ObscuredSByte(sbyte value) : this() { }
        static ObscuredSByte() { }

        public static void SetNewCryptoKey(sbyte newKey) { }
        public static sbyte EncryptDecrypt(sbyte value) { return default; }
        public static sbyte EncryptDecrypt(sbyte value, sbyte key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public sbyte GetEncrypted() { return default; }
        public void SetEncrypted(sbyte encrypted) { }
        public sbyte GetDecrypted() { return default; }
        private sbyte InternalDecrypt() { return default; }
        public static implicit operator ObscuredSByte(sbyte value) { return default; }
        public static implicit operator sbyte(ObscuredSByte value) { return default; }
        public static ObscuredSByte operator ++(ObscuredSByte input) { return default; }
        public static ObscuredSByte operator --(ObscuredSByte input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredSByte obj) { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public override int GetHashCode() { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
