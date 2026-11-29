using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class StreamedSpriteToImageManual : StreamingAsset<Sprite, Texture2D>
{
    [Header("Dependencies")]
    [SerializeField]
    protected Image image;
    private UnityAction onAssetSetManual;

    private class StreamedAssetSpriteHandler
    {
        private static readonly Dictionary<string, Sprite> sprites;

        public StreamedAssetSpriteHandler() { }
        static StreamedAssetSpriteHandler() { }

        public static Sprite GetSprite(string url) { return default; }
        public static void CacheSpriteUrl(string url, Sprite sprite) { }
    }

    public StreamedSpriteToImageManual() { }

    protected override void Start() { }
    public void Download(string url, UnityAction onAssetSet) { }
    protected override void OnDownloadFinished(UnityWebRequest www) { }
    private void OnAssetSetCallback() { }
    public void Reset() { }
    protected override void OnAssetSet() { }
}
