using System;
using System.Collections.Generic;
using System.Threading;

namespace UGUI.Portal.Scripts.Utils.Cache
{
    public class MemoryKgmCache<K, T> : IKgmCache<K, T>, IDisposable
    {
        private readonly Dictionary<K, KgmCacheItem<T>> cache;
        private readonly ReaderWriterLockSlim locker;
        private bool disposed;

        public MemoryKgmCache() { }

        public void Dispose() { }
        private void Dispose(bool disposing) { }
        public void Clear() { }
        public T Get(K key) { return default; }
        public bool TryGet(K key, out T value) { value = default; return default; }
        public void AddOrUpdate(K key, T value, int expirationSeconds, bool resetExpirationIfExists = false) { }
        public bool Exists(K key) { return default; }
    }
}
