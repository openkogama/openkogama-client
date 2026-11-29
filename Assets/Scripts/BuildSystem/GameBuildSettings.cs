using System;

namespace BuildSystem
{
    public static class GameBuildSettings
    {
        public static string VersionString { get => default; }
        public static string VersionStringNoBuild { get => default; }
        public static int VersionCode { get => default; }
        public static string ReleaseName { get => default; }
        public static string BranchName { get => default; }
        public static string BuildTime { get => default; }
        public static bool ShowDebugLogin { get => default; }
        public static string VersionGuid { get => default; }
        public static int LocalDiscCacheAssetVersion { get => default; }
        public static string UrlCacheAssetVersionArgument { get => default; }
        public static int VersionMajor { get => default; }
        public static int VersionMinor { get => default; }
        public static int VersionMicro { get => default; }
        public static int VersionBuild { get => default; }
        public static System.DateTime BuildTimeDateTime { get => default; }

        public static string GetBuildInfoString() { return default; }
        public static void SetStreamingAssetVersion(int version) { }
    }
}
