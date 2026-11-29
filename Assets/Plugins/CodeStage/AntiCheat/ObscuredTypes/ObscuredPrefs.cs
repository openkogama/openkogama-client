using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
    public static class ObscuredPrefs
    {
        private const byte VERSION = 2;
        private const string RAW_NOT_FOUND = "{not_found}";
        private const string DATA_SEPARATOR = "|";
        private static bool foreignSavesReported;
        private static string cryptoKey;
        private static string deviceId;
        private static uint deviceIdHash;
        public static Action onAlterationDetected;
        public static bool preservePlayerPrefs;
        public static Action onPossibleForeignSavesDetected;
        public static DeviceLockLevel lockToDevice;
        public static bool readForeignSaves;
        public static bool emergencyMode;
        private const char DEPRECATED_RAW_SEPARATOR = ':';
        private static string deprecatedDeviceId;

        public static string CryptoKey { get => default; set { } }
        public static string DeviceId { get => default; set { } }
        [Obsolete("This property is obsolete, please use DeviceId instead.")]
        internal static string DeviceID { get => default; set { } }
        private static uint DeviceIdHash { get => default; }
        private static string DeprecatedDeviceId { get => default; }

        internal enum DataType : byte
        {
            Unknown = 0,
            Int = 5,
            UInt = 10,
            String = 15,
            Float = 20,
            Double = 25,
            Decimal = 27,
            Long = 30,
            ULong = 32,
            Bool = 35,
            ByteArray = 40,
            Vector2 = 45,
            Vector3 = 50,
            Quaternion = 55,
            Color = 60,
            Rect = 65
        }

        public enum DeviceLockLevel : byte
        {
            None = 0,
            Soft = 1,
            Strict = 2
        }

        static ObscuredPrefs() { }

        public static void ForceLockToDeviceInit() { }
        [Obsolete("This method is obsolete, use property CryptoKey instead")]
        internal static void SetNewCryptoKey(string newKey) { }
        public static void SetInt(string key, int value) { }
        public static int GetInt(string key) { return default; }
        public static int GetInt(string key, int defaultValue) { return default; }
        internal static string EncryptIntValue(string key, int value) { return default; }
        internal static int DecryptIntValue(string key, string encryptedInput, int defaultValue) { return default; }
        public static void SetUInt(string key, uint value) { }
        public static uint GetUInt(string key) { return default; }
        public static uint GetUInt(string key, uint defaultValue) { return default; }
        private static string EncryptUIntValue(string key, uint value) { return default; }
        private static uint DecryptUIntValue(string key, string encryptedInput, uint defaultValue) { return default; }
        public static void SetString(string key, string value) { }
        public static string GetString(string key) { return default; }
        public static string GetString(string key, string defaultValue) { return default; }
        internal static string EncryptStringValue(string key, string value) { return default; }
        internal static string DecryptStringValue(string key, string encryptedInput, string defaultValue) { return default; }
        public static void SetFloat(string key, float value) { }
        public static float GetFloat(string key) { return default; }
        public static float GetFloat(string key, float defaultValue) { return default; }
        internal static string EncryptFloatValue(string key, float value) { return default; }
        internal static float DecryptFloatValue(string key, string encryptedInput, float defaultValue) { return default; }
        public static void SetDouble(string key, double value) { }
        public static double GetDouble(string key) { return default; }
        public static double GetDouble(string key, double defaultValue) { return default; }
        private static string EncryptDoubleValue(string key, double value) { return default; }
        private static double DecryptDoubleValue(string key, string encryptedInput, double defaultValue) { return default; }
        public static void SetDecimal(string key, decimal value) { }
        public static decimal GetDecimal(string key) { return default; }
        public static decimal GetDecimal(string key, decimal defaultValue) { return default; }
        private static string EncryptDecimalValue(string key, decimal value) { return default; }
        private static decimal DecryptDecimalValue(string key, string encryptedInput, decimal defaultValue) { return default; }
        public static void SetLong(string key, long value) { }
        public static long GetLong(string key) { return default; }
        public static long GetLong(string key, long defaultValue) { return default; }
        private static string EncryptLongValue(string key, long value) { return default; }
        private static long DecryptLongValue(string key, string encryptedInput, long defaultValue) { return default; }
        public static void SetULong(string key, ulong value) { }
        public static ulong GetULong(string key) { return default; }
        public static ulong GetULong(string key, ulong defaultValue) { return default; }
        private static string EncryptULongValue(string key, ulong value) { return default; }
        private static ulong DecryptULongValue(string key, string encryptedInput, ulong defaultValue) { return default; }
        public static void SetBool(string key, bool value) { }
        public static bool GetBool(string key) { return default; }
        public static bool GetBool(string key, bool defaultValue) { return default; }
        private static string EncryptBoolValue(string key, bool value) { return default; }
        private static bool DecryptBoolValue(string key, string encryptedInput, bool defaultValue) { return default; }
        public static void SetByteArray(string key, byte[] value) { }
        public static byte[] GetByteArray(string key) { return default; }
        public static byte[] GetByteArray(string key, byte defaultValue, int defaultLength) { return default; }
        private static string EncryptByteArrayValue(string key, byte[] value) { return default; }
        private static byte[] DecryptByteArrayValue(string key, string encryptedInput, byte defaultValue, int defaultLength) { return default; }
        private static byte[] ConstructByteArray(byte value, int length) { return default; }
        public static void SetVector2(string key, Vector2 value) { }
        public static Vector2 GetVector2(string key) { return default; }
        public static Vector2 GetVector2(string key, Vector2 defaultValue) { return default; }
        private static string EncryptVector2Value(string key, Vector2 value) { return default; }
        private static Vector2 DecryptVector2Value(string key, string encryptedInput, Vector2 defaultValue) { return default; }
        public static void SetVector3(string key, Vector3 value) { }
        public static Vector3 GetVector3(string key) { return default; }
        public static Vector3 GetVector3(string key, Vector3 defaultValue) { return default; }
        private static string EncryptVector3Value(string key, Vector3 value) { return default; }
        private static Vector3 DecryptVector3Value(string key, string encryptedInput, Vector3 defaultValue) { return default; }
        public static void SetQuaternion(string key, Quaternion value) { }
        public static Quaternion GetQuaternion(string key) { return default; }
        public static Quaternion GetQuaternion(string key, Quaternion defaultValue) { return default; }
        private static string EncryptQuaternionValue(string key, Quaternion value) { return default; }
        private static Quaternion DecryptQuaternionValue(string key, string encryptedInput, Quaternion defaultValue) { return default; }
        public static void SetColor(string key, Color32 value) { }
        public static Color32 GetColor(string key) { return default; }
        public static Color32 GetColor(string key, Color32 defaultValue) { return default; }
        private static string EncryptColorValue(string key, uint value) { return default; }
        public static void SetRect(string key, Rect value) { }
        public static Rect GetRect(string key) { return default; }
        public static Rect GetRect(string key, Rect defaultValue) { return default; }
        private static string EncryptRectValue(string key, Rect value) { return default; }
        private static Rect DecryptRectValue(string key, string encryptedInput, Rect defaultValue) { return default; }
        public static void SetRawValue(string key, string encryptedValue) { }
        public static string GetRawValue(string key) { return default; }
        internal static DataType GetRawValueType(string value) { return default; }
        internal static string EncryptKey(string key) { return default; }
        public static bool HasKey(string key) { return default; }
        public static void DeleteKey(string key) { }
        public static void DeleteAll() { }
        public static void Save() { }
        private static string GetEncryptedPrefsString(string key, string encryptedKey) { return default; }
        private static string EncryptData(string key, byte[] cleanBytes, DataType type) { return default; }
        internal static byte[] DecryptData(string key, string encryptedInput) { return default; }
        private static uint CalculateChecksum(string input) { return default; }
        private static void SavesTampered() { }
        private static void PossibleForeignSavesDetected() { }
        private static string GetDeviceId() { return default; }
        private static byte[] EncryptDecryptBytes(byte[] bytes, int dataLength, string key) { return default; }
        private static string DeprecatedDecryptValue(string value) { return default; }
        private static string DeprecatedCalculateChecksum(string input) { return default; }
    }
}
