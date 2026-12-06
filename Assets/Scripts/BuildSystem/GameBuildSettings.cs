using System;

namespace BuildSystem
{
    public static class GameBuildSettings
    {
        public static string VersionString => GeneratedBuildData.VERSION_STRING;
        public static string VersionStringNoBuild => GeneratedBuildData.VERSION_STRING_NO_BUILD;
        public static int VersionCode => GeneratedBuildData.VERSION_CODE;
        public static string ReleaseName => GeneratedBuildData.RELEASE_NAME;
        public static string BranchName => GeneratedBuildData.BRANCH_NAME;
        public static string BuildTime => GeneratedBuildData.BUILD_TIME_FORMATTED;
        public static bool ShowDebugLogin => GeneratedBuildData.SHOW_DEBUG_LOGIN;
        public static string VersionGuid => GeneratedBuildData.VERSION_GUID;
        public static int LocalDiscCacheAssetVersion => GeneratedBuildData.STREAMING_ASSETS_VERSION;
        public static string UrlCacheAssetVersionArgument => GeneratedBuildData.URL_CACHE_ASSET_VERSION_ARGUMENT;
        public static int VersionMajor => GeneratedBuildData.VERSION_MAJOR;
        public static int VersionMinor => GeneratedBuildData.VERSION_MINOR;
        public static int VersionMicro => GeneratedBuildData.VERSION_MICRO;
        public static int VersionBuild => GeneratedBuildData.VERSION_BUILD;
        public static System.DateTime BuildTimeDateTime => GeneratedBuildData.BuildDateTime;

        public static string GetBuildInfoString()
        {
            return GeneratedBuildData.BUILD_INFO_STRING;
        }

        public static void SetStreamingAssetVersion(int version)
        {
            UnityEngine.Debug.LogWarning("SetStreamingAssetVersion has no effect with generated build data. Update your build settings and regenerate instead.");
        }
    }
}
