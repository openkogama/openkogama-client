using System;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public class Post : WebRequest
    {
        private readonly string payload;

        public Post(string urlPath, string authToken, string payload, Action<WebResponse> callback)
            : base(urlPath, authToken, callback)
        {
            this.payload = payload;
        }

        protected override UnityWebRequest CreateRequest() { return default; }
    }
}
