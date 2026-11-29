using System;
using UnityEngine.Networking;

public class CachedGetRequest : GetRequest
{
    public CachedGetRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority) : base(default(string), default(Action<UnityWebRequest>), default(WWWRequestPriority)) { }

    public virtual bool FoundInCache(AsyncWWWManager.Cache cache) { return default; }
    protected void AddToCallback(Action<UnityWebRequest> callbackOther) { }
}
