using UnityEngine;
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

        protected WebRequest(string urlPath, Action<WebResponse> callback)
        {
            url = urlPath;
            this.callback = callback;
        }

        protected WebRequest(string urlPath, string authToken, Action<WebResponse> callback)
            : this(urlPath, callback)
        {
            this.authToken = authToken;
        }

        protected abstract UnityWebRequest CreateRequest();

        public IEnumerator DoRequest()
        {
            using (UnityWebRequest request = CreateRequest())
            {
                if (authToken != null)
                {
                    request.SetRequestHeader("Authorization", "Bearer " + authToken);
                }
                yield return request.SendWebRequest();
                WebResponse webResponse = new WebResponse();
                switch (request.result)
                {
                case UnityWebRequest.Result.InProgress:
                    break;
                case UnityWebRequest.Result.Success:
                    webResponse.Content = request.downloadHandler.text;
                    webResponse.IsOk = true;
                    break;
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(url + ": Error: " + request.error);
                    webResponse.IsOk = false;
                    webResponse.ErrorMessage = request.error;
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    webResponse.Content = request.downloadHandler.text;
                    Debug.LogError(url + ": HTTP Error: " + request.error + " - " + webResponse.Content);
                    webResponse.IsOk = false;
                    webResponse.ErrorMessage = webResponse.Content;
                    break;
                default:
                    Debug.Log(string.Format("{0}: Unknown Result state: {1}", url, request.result));
                    webResponse.IsOk = false;
                    webResponse.ErrorMessage = request.error;
                    break;
                }
                callback(webResponse);
            }
        }
    }
}
