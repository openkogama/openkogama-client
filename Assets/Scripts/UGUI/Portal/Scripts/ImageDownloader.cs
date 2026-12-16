using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace UGUI.Portal.Scripts
{
    public static class ImageDownloader
    {
        public static readonly DefaultImages DefaultImages = new DefaultImages();

        static ImageDownloader() { }

        public static IEnumerator Get(string url, Action<Sprite> onSuccess, Action<string> onError) { return default; }
    }
}
