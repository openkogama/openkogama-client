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
            public int VersionCode => int.Parse(string.Format("{0}{1:00}{2:000}", Major, Minor, Micro));
            public string VersionString => string.Format("{0}.{1}.{2}.{3}", Major, Minor, Micro, Build);
            public string VersionStringNoBuild => string.Format("{0}.{1}.{2}", Major, Minor, Micro);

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
            public string UrlCacheAssetVersionArgument => string.Format("?version={0}", StreamingAssetsVersion);
            [JsonIgnore]
            public string BuildTimeString => BuildTime.ToString();
            [JsonIgnore]
            public int LocalDiscCacheAssetVersion { get => default; }

            public BuildMetadata() { }
        }

        public RuntimeBuildData() { }
    }
}
