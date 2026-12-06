using System;
using BuildSystem;
using UnityEngine.Networking;

public class AssetBundleRequest : GetRequest
{
    public AssetBundleRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority)
        : base(path, callback, requestPriority)
    {
    }

    protected override UnityWebRequest Create()
    {
        string uri = path + GameBuildSettings.UrlCacheAssetVersionArgument;
        uint crc = 0u;
        uint localDiscCacheAssetVersion = (uint)GameBuildSettings.LocalDiscCacheAssetVersion;
        return UnityWebRequestAssetBundle.GetAssetBundle(uri, localDiscCacheAssetVersion, crc);
    }
}
