using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class SerializableDictionary<SerializedKeyType, SerializedValueType> : ISerializationCallbackReceiver
    {
        private Dictionary<SerializedKeyType, SerializedValueType> _dictionary;
        [SerializeField]
        private List<SerializedKeyType> _serializedKeys;
        [SerializeField]
        private List<SerializedValueType> _serializedValues;

        public Dictionary<SerializedKeyType, SerializedValueType> Dictionary { get => default; }
        public SerializedValueType this[SerializedKeyType index] { get => default; set {} }

        public SerializableDictionary() { }

        public void OnBeforeSerialize() { }
        public void OnAfterDeserialize() { }
        public void Clear() { }
        public void Add(SerializedKeyType key, SerializedValueType value) { }
        public bool ContainsKey(SerializedKeyType key) { return default; }
        public void Copy(SerializableDictionary<SerializedKeyType, SerializedValueType> other) { }
        public void RemoveNullKeys() { }
    }
}
