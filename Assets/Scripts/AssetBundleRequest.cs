using System;
using UnityEngine.Networking;

public class AssetBundleRequest : GetRequest
{
    public AssetBundleRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority)
        : base(path, callback, requestPriority)
    {
    }

    protected override UnityWebRequest Create() { return default; }
}
