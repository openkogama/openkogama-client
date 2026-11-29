using System;
using CodeStage.AntiCheat.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    [Serializable]
    public struct ObscuredFloat : IEquatable<CodeStage.AntiCheat.ObscuredTypes.ObscuredFloat>, IFormattable
    {
        private static int cryptoKey;
        [SerializeField]
        private int currentCryptoKey;
        [SerializeField]
        private ACTkByte4 hiddenValue;
        [FormerlySerializedAs("hiddenValue")]
        [SerializeField]
        private byte[] hiddenValueOld;
        [SerializeField]
        private float fakeValue;
        [SerializeField]
        private bool inited;

        private struct FloatIntBytesUnion
        {
            public float f;
            public int i;
            public ACTkByte4 b4;
        }

        private ObscuredFloat(ACTkByte4 value) : this() { }
        static ObscuredFloat() { }

        public static void SetNewCryptoKey(int newKey) { }
        public static int Encrypt(float value) { return default; }
        public static int Encrypt(float value, int key) { return default; }
        private static ACTkByte4 InternalEncrypt(float value) { return default; }
        private static ACTkByte4 InternalEncrypt(float value, int key) { return default; }
        public static float Decrypt(int value) { return default; }
        public static float Decrypt(int value, int key) { return default; }
        public void ApplyNewCryptoKey() { }
        public void RandomizeCryptoKey() { }
        public int GetEncrypted() { return default; }
        public void SetEncrypted(int encrypted) { }
        public float GetDecrypted() { return default; }
        private float InternalDecrypt() { return default; }
        public static implicit operator ObscuredFloat(float value) { return default; }
        public static implicit operator float(ObscuredFloat value) { return default; }
        public static ObscuredFloat operator ++(ObscuredFloat input) { return default; }
        public static ObscuredFloat operator --(ObscuredFloat input) { return default; }
        public override bool Equals(object obj) { return default; }
        public bool Equals(ObscuredFloat obj) { return default; }
        public override int GetHashCode() { return default; }
        public override string ToString() { return default; }
        public string ToString(string format) { return default; }
        public string ToString(IFormatProvider provider) { return default; }
        public string ToString(string format, IFormatProvider provider) { return default; }
    }
}
