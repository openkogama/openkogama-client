using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public static class Urls
    {
        public static OnStreamingAssetsUrlAvailable onStreamingAssetsUrlAvailable;
        private static string streamingAssets;
        private static string api;

        public static string XPLimit { get => default; }
        public static string Level { get => default; }
        public static string InitialData { get => default; }
        public static string StreamingAssets { get => default; }
        public static string API { get => default; }

        public delegate void OnStreamingAssetsUrlAvailable();

        static Urls() { }

        public static void Init(string apiUrl, string streamingAssetsUrl) { }
        public static bool StreamingAssetUrlReady() { return default; }
        private static void ValidateGet(string value) { }
    }
}
