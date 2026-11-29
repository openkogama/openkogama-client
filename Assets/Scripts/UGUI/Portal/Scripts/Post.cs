using System;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public class Post : WebRequest
    {
        private readonly string payload;

        public Post(string urlPath, string authToken, string payload, Action<WebResponse> callback) : base(default(string), default(Action<WebResponse>)) { }

        protected override UnityWebRequest CreateRequest() { return default; }
    }
}
