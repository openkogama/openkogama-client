using System;
using UnityEngine;

namespace UGUI.Portal.Scripts.Utils.Cache
{
    public class KgmCacheManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        private int timeoutImages = 120;
        private readonly MemoryKgmCache<string, Sprite> contentImagesCache = new MemoryKgmCache<string, Sprite>();

        public static KgmCacheManager Instance { get; private set; }

        public KgmCacheManager() { }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(this);
                return;
            }
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }

        public void DownloadImage(string imageUrl, Action<Sprite> onSuccess, Action<string> onError)
        {
            if (contentImagesCache.TryGet(imageUrl, out Sprite cachedSprite))
            {
                if (onSuccess != null)
                {
                    onSuccess(cachedSprite);
                }
                return;
            }
            StartCoroutine(ImageDownloader.Get(imageUrl, (Sprite sprite) =>
            {
                contentImagesCache.AddOrUpdate(imageUrl, sprite, timeoutImages, false);
                if (onSuccess != null)
                {
                    onSuccess(sprite);
                }
            }, onError));
        }
    }
}
