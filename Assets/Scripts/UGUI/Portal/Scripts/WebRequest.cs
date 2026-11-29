using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public abstract class WebRequest
    {
        protected readonly string url;
        private readonly Action<WebResponse> callback;
        private readonly string authToken;

        protected WebRequest(string urlPath, Action<WebResponse> callback) { }
        protected WebRequest(string urlPath, string authToken, Action<WebResponse> callback) { }

        protected abstract UnityWebRequest CreateRequest();
        public IEnumerator DoRequest() { return default; }
    }
}
