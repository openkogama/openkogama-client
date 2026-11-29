using System;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public class Get : WebRequest
    {
        private readonly DownloadHandler downloadHandler;

        public Get(string url, Action<WebResponse> callback) : base(default(string), default(Action<WebResponse>)) { }
        public Get(string url, DownloadHandler downloadHandler, Action<WebResponse> callback) : base(default(string), default(Action<WebResponse>)) { }
        public Get(string urlPath, string authToken, Action<WebResponse> callback) : base(default(string), default(Action<WebResponse>)) { }

        protected override UnityWebRequest CreateRequest() { return default; }
    }
}
