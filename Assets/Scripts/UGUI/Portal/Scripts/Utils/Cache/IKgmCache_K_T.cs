using System;

namespace UGUI.Portal.Scripts.Utils.Cache
{
    public interface IKgmCache<K, T>
    {
        void Clear();
        bool Exists(K key);
        T Get(K key);
        bool TryGet(K key, out T value);
        void AddOrUpdate(K key, T value, int expirationSeconds, bool resetExpirationIfExists = false);
    }
}
