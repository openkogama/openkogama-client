using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class ObjectPool
    {
        private GameObject _sourceObject;
        private GrowMode _growMode;
        private int _growAmount;
        private List<GameObject> _pooledObjects;
        private Transform _pooledParent;

        public GrowMode PoolGrowMode
        {
            get
            {
                return _growMode;
            }
            set
            {
                _growMode = value;
            }
        }

        public int GrowAmount { get => default; set { } }

        public enum GrowMode
        {
            None = 0,
            Increment = 1,
            ByAmount = 2
        }

        public ObjectPool(GameObject sourceObject, int numPooled, GrowMode growMode) { }

        public void SetPooledObjectsParent(Transform parent) { }
        public GameObject GetPooledObject() { return default; }
        public void MarkAsUnused(GameObject gameObject) { }
        public void MarkAllAsUnused() { }
        private void Grow() { }
        private GameObject CreatePooledObject() { return default; }
    }
}
