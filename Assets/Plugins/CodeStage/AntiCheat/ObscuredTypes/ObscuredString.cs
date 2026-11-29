using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public sealed class ObscuredString
    {
        private static string cryptoKey;
        [SerializeField]
        private string currentCryptoKey;
        [SerializeField]
        private byte[] hiddenValue;
        [SerializeField]
        private string fakeValue;
        [SerializeField]
        private bool inited;

        public int Length { get => default; }

        private ObscuredString() { }
        private ObscuredString(byte[] value) { }
        static ObscuredString() { }

        public static void SetNewCryptoKey(string newKey) { }
        public static string EncryptDecrypt(string value) { return default; }
        public static string EncryptDecrypt(string value, string key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public string GetEncrypted() { return default; }
        public void SetEncrypted(string encrypted) { }
        public string GetDecrypted() { return default; }
        private static byte[] InternalEncrypt(string value) { return default; }
        private static byte[] InternalEncrypt(string value, string key) { return default; }
        private string InternalDecrypt() { return default; }
        public static implicit operator ObscuredString(string value) { return default; }
        public static implicit operator string(ObscuredString value) { return default; }
        public override string ToString() { return default; }
        public static bool operator ==(ObscuredString a, ObscuredString b) { return default; }
        public static bool operator !=(ObscuredString a, ObscuredString b) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredString value) { return default; }
        public bool Equals(ObscuredString value, StringComparison comparisonType) { return default; }
        public override int GetHashCode() { return default; }
        private static byte[] GetBytes(string str) { return default; }
        private static string GetString(byte[] bytes) { return default; }
        private static bool ArraysEquals(byte[] a1, byte[] a2) { return default; }
    }
}
