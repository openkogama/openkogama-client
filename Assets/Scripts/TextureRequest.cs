using System;
using UnityEngine.Networking;

public class TextureRequest : GetRequest
{
    private bool ReadableTextureData { get; set; }

    public TextureRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority, bool readable = false) : base(default(string), default(Action<UnityWebRequest>), default(WWWRequestPriority)) { }

    protected override UnityWebRequest Create() { return default; }
}
