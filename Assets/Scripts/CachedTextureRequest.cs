using System;
using BuildSystem;
using UnityEngine.Networking;

public class CachedTextureRequest : CachedGetRequest
{
    private bool ReadableTextureData { get; set; }

    public CachedTextureRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority, bool readable = false)
        : base(path, callback, requestPriority)
    {
        ReadableTextureData = readable;
    }

    protected override UnityWebRequest Create()
    {
        string uri = path + GameBuildSettings.UrlCacheAssetVersionArgument;
        return UnityWebRequestTexture.GetTexture(uri, !ReadableTextureData);
    }
}
