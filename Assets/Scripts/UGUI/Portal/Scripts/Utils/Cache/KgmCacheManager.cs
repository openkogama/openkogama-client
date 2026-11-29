using System;
using UnityEngine;

namespace UGUI.Portal.Scripts.Utils.Cache
{
    public class KgmCacheManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        private int timeoutImages;
        private readonly MemoryKgmCache<string, Sprite> contentImagesCache;

        public static KgmCacheManager Instance { get; private set; }

        public KgmCacheManager() { }

        private void Awake() { }
        public void DownloadImage(string imageUrl, Action<Sprite> onSuccess, Action<string> onError) { }
    }
}
