using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredBool : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredBool>
    {
        private static byte cryptoKey;
        [SerializeField]
        private byte currentCryptoKey;
        [SerializeField]
        private int hiddenValue;
        [SerializeField]
        private bool fakeValue;
        [SerializeField]
        private bool fakeValueChanged;
        [SerializeField]
        private bool inited;

        private ObscuredBool(int value) : this() { }
        static ObscuredBool() { }

        public static void SetNewCryptoKey(byte newKey) { }
        public static int Encrypt(bool value) { return default; }
        public static int Encrypt(bool value, byte key) { return default; }
        public static bool Decrypt(int value) { return default; }
        public static bool Decrypt(int value, byte key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public int GetEncrypted() { return default; }
        public void SetEncrypted(int encrypted) { }
        public bool GetDecrypted() { return default; }
        private bool InternalDecrypt() { return default; }
        public static implicit operator ObscuredBool(bool value) { return default; }
        public static implicit operator bool(ObscuredBool value) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredBool obj) { return default; }
        public override int GetHashCode() { return default; }
        public override string ToString() { return default; }
    }
}
