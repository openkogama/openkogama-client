using UnityEngine;
using Newtonsoft.Json;
using System;
using System.Collections;

namespace UGUI.Portal.Scripts
{
    public class SessionLocator
    {
        private readonly string url;

        public SessionLocator(string url)
        {
            this.url = url;
        }

        public IEnumerator CreateRequest(GameDto gameDto, Action<SessionLocatorResponse> onSuccess, Action<string> onError)
        {
            return new Get($"{url}?objectID={gameDto.id}&profileID=0&lang=en_US&type=play", (WebResponse response) =>
            {
                Debug.Log("Got response: " + response.Content);
                if (!response.IsOk)
                {
                    if (onError != null)
                    {
                        onError(response.ErrorMessage);
                    }
                    return;
                }
                SessionLocatorResponse obj = JsonConvert.DeserializeObject<SessionLocatorResponse>(response.Content);
                if (onSuccess != null)
                {
                    onSuccess(obj);
                }
            }).DoRequest();
        }
    }
}
