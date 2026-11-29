using System;
using UnityEngine.Networking;

public class AssetBundleRequest : GetRequest
{
    public AssetBundleRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority) : base(default(string), default(Action<UnityWebRequest>), default(WWWRequestPriority)) { }

    protected override UnityWebRequest Create() { return default; }
}
