using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class SceneOverlapFilter
    {
        private List<GameObjectType> _allowedObjectTypes;
        private List<GameObject> _ignoreObjects;
        private int _layerMask;

        public List<GameObjectType> AllowedObjectTypes { get => default; }
        public List<GameObject> IgnoreObjects { get => default; }
        public int LayerMask { get => default; set { } }

        public SceneOverlapFilter() { }

        public void FilterOverlaps(List<GameObject> gameObjects) { }
    }
}
