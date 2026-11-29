using System;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredChar : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredChar>
    {
        private static char cryptoKey;
        private char currentCryptoKey;
        private char hiddenValue;
        private char fakeValue;
        private bool inited;

        private ObscuredChar(char value) : this() { }
        static ObscuredChar() { }

        public static void SetNewCryptoKey(char newKey) { }
        public static char EncryptDecrypt(char value) { return default; }
        public static char EncryptDecrypt(char value, char key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public char GetEncrypted() { return default; }
        public void SetEncrypted(char encrypted) { }
        public char GetDecrypted() { return default; }
        private char InternalDecrypt() { return default; }
        public static implicit operator ObscuredChar(char value) { return default; }
        public static implicit operator char(ObscuredChar value) { return default; }
        public static ObscuredChar operator ++(ObscuredChar input) { return default; }
        public static ObscuredChar operator --(ObscuredChar input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredChar obj) { return default; }
        public override string ToString() { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public override int GetHashCode() { return default; }
    }
}
