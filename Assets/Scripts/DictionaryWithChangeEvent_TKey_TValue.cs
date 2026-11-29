using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public class DictionaryWithChangeEvent<TKey, TValue> : IDictionary<TKey, TValue>
{
    private IDictionary<TKey, TValue> dictionary;
    public OnDictionaryChangeDelegate OnDictionaryChange;

    public bool IsReadOnly { get => default; }
    public int Count { get => default; }
    public ICollection<TKey> Keys { get => default; }
    public ICollection<TValue> Values { get => default; }
    public TValue this[TKey key] { get => default; set {} }

    public delegate void OnDictionaryChangeDelegate(IDictionary<TKey, TValue> dictionary);

    public DictionaryWithChangeEvent() { }

    public void Add(KeyValuePair<TKey, TValue> pair) { }
    public void Add(TKey key, TValue value) { }
    public bool Remove(KeyValuePair<TKey, TValue> pair) { return default; }
    public bool Remove(TKey key) { return default; }
    public void Clear() { }
    public bool Contains(KeyValuePair<TKey, TValue> pair) { return default; }
    public bool ContainsKey(TKey key) { return default; }
    IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator() { return default; }
    public IEnumerator GetEnumerator() { return default; }
    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }
    private void NotifyDictionaryChange() { }
    public bool TryGetValue(TKey key, out TValue value) { value = default; return default; }
}
