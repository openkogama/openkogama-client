using System;
using UnityEngine.Networking;

public class CachedAssetBundleRequest : CachedGetRequest
{
    public CachedAssetBundleRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority) { }

    protected override UnityWebRequest Create() { return default; }
}
