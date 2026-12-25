using UnityEngine;
using System.Text;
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

        protected override UnityWebRequest CreateRequest()
        {
            Debug.Log("Creating post request with payload[" + payload + "]");
            UnityWebRequest unityWebRequest = UnityWebRequest.PostWwwForm(url, string.Empty);
            if (!string.IsNullOrWhiteSpace(payload))
            {
                unityWebRequest.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(payload));
            }
            unityWebRequest.SetRequestHeader("content-type", "application/json; charset=UTF-8");
            unityWebRequest.SetRequestHeader("accept", "application/json; charset=UTF-8");
            return unityWebRequest;
        }
    }
}
