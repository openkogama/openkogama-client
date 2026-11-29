using System;
using UnityEngine.Networking;

public class CustomPostRequest : AsyncWebRequest
{
    public CustomPostRequest(UnityWebRequest request, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority) { }

    protected override UnityWebRequest Create() { return default; }
}
