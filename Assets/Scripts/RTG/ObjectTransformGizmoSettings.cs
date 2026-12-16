using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ObjectTransformGizmoSettings : Settings
    {
        [SerializeField]
        private int _transformableLayers = -1;
        private HashSet<GameObject> _nonTransformableObjects = new HashSet<GameObject>();

        public int TransformableLayers
        {
            get
            {
                return _transformableLayers;
            }
            set
            {
                _transformableLayers = value;
            }
        }

        public ObjectTransformGizmoSettings() { }

        public bool IsLayerTransformable(int objectLayer) { return default; }
        public void SetLayerTransformable(int objectLayer, bool isTransformable) { }
        public bool IsObjectTransformable(GameObject gameObject) { return default; }
        public void SetObjectTransformable(GameObject gameObject, bool isTransformable) { }
        public void SetObjectCollectionTransformable(List<GameObject> gameObjectCollection, bool areTransformable) { }
    }
}
