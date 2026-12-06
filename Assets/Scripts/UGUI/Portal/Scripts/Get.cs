using System;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public class Get : WebRequest
    {
        private readonly DownloadHandler downloadHandler;

        public Get(string url, Action<WebResponse> callback)
            : base(url, callback)
        {
        }

        public Get(string url, DownloadHandler downloadHandler, Action<WebResponse> callback)
            : base(url, callback)
        {
            this.downloadHandler = downloadHandler;
        }

        public Get(string urlPath, string authToken, Action<WebResponse> callback)
            : base(urlPath, authToken, callback)
        {
        }

        protected override UnityWebRequest CreateRequest()
        {
            UnityWebRequest unityWebRequest = UnityWebRequest.Get(url);
            if (downloadHandler != null)
            {
                unityWebRequest.downloadHandler = downloadHandler;
            }
            return unityWebRequest;
        }
    }
}
