using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class SceneOverlapFilter
    {
        private List<GameObjectType> _allowedObjectTypes = new List<GameObjectType>();
        private List<GameObject> _ignoreObjects = new List<GameObject>();
        private int _layerMask = -1;

        public List<GameObjectType> AllowedObjectTypes => _allowedObjectTypes;
        public List<GameObject> IgnoreObjects => _ignoreObjects;

        public int LayerMask
        {
            get
            {
                return _layerMask;
            }
            set
            {
                _layerMask = value;
            }
        }

        public SceneOverlapFilter() { }

        public void FilterOverlaps(List<GameObject> gameObjects) { }
    }
}
