using System;

namespace UGUI.Portal.Scripts.Utils.Cache
{
    public class KgmCacheItem<T>
    {
        private int expiration;
        private float timer;

        public T Item { get; private set; }

        public KgmCacheItem(T i, int e, float t) { }

        public KgmCacheItem<T> Update(T value, int expirationSeconds) { return default; }
        public KgmCacheItem<T> Update(T value, int expirationSeconds, float t) { return default; }
        public bool IsExpired(float time) { return default; }
    }
}
