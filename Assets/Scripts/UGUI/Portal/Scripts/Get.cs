using System;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public class Get : WebRequest
    {
        private readonly DownloadHandler downloadHandler;

        public Get(string url, Action<WebResponse> callback) { }
        public Get(string url, DownloadHandler downloadHandler, Action<WebResponse> callback) { }
        public Get(string urlPath, string authToken, Action<WebResponse> callback) { }

        protected override UnityWebRequest CreateRequest() { return default; }
    }
}
