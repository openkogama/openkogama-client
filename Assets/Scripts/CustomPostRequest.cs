using System;
using UnityEngine.Networking;

public class CustomPostRequest : AsyncWebRequest
{
    public CustomPostRequest(UnityWebRequest request, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority) : base(default(string), default(Action<UnityWebRequest>), default(WWWRequestPriority)) { }

    protected override UnityWebRequest Create() { return default; }
}
