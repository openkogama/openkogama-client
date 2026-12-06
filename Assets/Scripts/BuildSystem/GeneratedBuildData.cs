using System;

namespace BuildSystem
{
    public static class GeneratedBuildData
    {
        public const int VERSION_MAJOR = 3;
        public const int VERSION_MINOR = 5;
        public const int VERSION_MICRO = 25;
        public const int VERSION_BUILD = 0;
        public const string VERSION_GUID = "5518bfb2-ad37-49bb-883f-9712d2ad3925";
        public const int VERSION_CODE = 305025;
        public const string VERSION_STRING = "3.5.25.0";
        public const string VERSION_STRING_NO_BUILD = "3.5.25";
        public const string BRANCH_NAME = "release/2026-02-10Maintenance";
        public const string BUILD_TIME_STRING = "2026-02-10T10:41:17.0000000";
        public const string RELEASE_NAME = "Maintenance";
        public const bool SHOW_DEBUG_LOGIN = false;
        public const int STREAMING_ASSETS_VERSION = 613722705;
        public const string URL_CACHE_ASSET_VERSION_ARGUMENT = "?version=613722705";
        public const string BUILD_TIME_FORMATTED = "2/10/2026 10:41:17 AM";
        private static System.DateTime? _buildDateTime;
        public const string BUILD_INFO_STRING = "Build Info - Version: 3.5.25.0, Release: Maintenance, Branch: release/2026-02-10Maintenance, Time: 2/10/2026 10:41:17 AM";

        public static System.DateTime BuildDateTime
        {
            get
            {
                if (!_buildDateTime.HasValue)
                {
                    _buildDateTime = System.DateTime.Parse(BUILD_TIME_STRING);
                }
                return _buildDateTime.Value;
            }
        }
    }
}
