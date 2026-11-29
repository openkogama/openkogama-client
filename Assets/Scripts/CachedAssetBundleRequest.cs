using System;
using UnityEngine.Networking;

public class CachedAssetBundleRequest : CachedGetRequest
{
    public CachedAssetBundleRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority) : base(default(string), default(Action<UnityWebRequest>), default(WWWRequestPriority)) { }

    protected override UnityWebRequest Create() { return default; }
}
