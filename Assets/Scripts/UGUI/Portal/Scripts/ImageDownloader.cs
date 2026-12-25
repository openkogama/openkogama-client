using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public static class ImageDownloader
    {
        public static readonly DefaultImages DefaultImages = new DefaultImages();

        public static IEnumerator Get(string url, Action<Sprite> onSuccess, Action<string> onError)
        {
            DownloadHandlerBuffer buffer = new DownloadHandlerBuffer();
            return new Get(url, buffer, (WebResponse response) =>
            {
                if (!response.IsOk)
                {
                    if (onError != null)
                    {
                        onError("Could not get game image from url: " + url);
                    }
                    return;
                }
                Texture2D texture2D = new Texture2D(1, 1);
                if (!texture2D.LoadImage(buffer.data))
                {
                    if (onError != null)
                    {
                        onError("Could not load image data into texture");
                    }
                    return;
                }
                Sprite obj = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(texture2D.width * 0.5f, texture2D.height * 0.5f));
                if (onSuccess != null)
                {
                    onSuccess(obj);
                }
            }).DoRequest();
        }
    }
}
