using System;
using Newtonsoft.Json;

namespace BuildSystem
{
    [Serializable]
    public class RuntimeBuildData
    {
        public VersionInfo Version { get; set; } = new VersionInfo();
        public BuildMetadata Metadata { get; set; } = new BuildMetadata();

        [Serializable]
        public class VersionInfo
        {
            public int Major { get; set; }
            public int Minor { get; set; }
            public int Micro { get; set; }
            public int Build { get; set; }
            public string Guid { get; set; }
            public int VersionCode { get => default; }
            public string VersionString { get => default; }
            public string VersionStringNoBuild { get => default; }

            public VersionInfo() { }
        }

        public class BuildMetadata
        {
            public string BranchName { get; set; }
            public System.DateTime BuildTime { get; set; }
            public string ReleaseName { get; set; }
            public bool ShowDebugLogin { get; set; }
            public int StreamingAssetsVersion { get; set; }
            [JsonIgnore]
            public string UrlCacheAssetVersionArgument { get => default; }
            [JsonIgnore]
            public string BuildTimeString { get => default; }
            [JsonIgnore]
            public int LocalDiscCacheAssetVersion { get => default; }

            public BuildMetadata() { }
        }

        public RuntimeBuildData() { }
    }
}
