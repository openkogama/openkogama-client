using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class SceneTree
    {
        private static float _nonMeshObjectSize = 0.0001f;
        private SphereTree<GameObject> _objectTree = new SphereTree<GameObject>();
        private List<SphereTreeNodeRayHit<GameObject>> _nodeHitBuffer = new List<SphereTreeNodeRayHit<GameObject>>();
        private List<SphereTreeNode<GameObject>> _nodeBuffer = new List<SphereTreeNode<GameObject>>();
        private Dictionary<GameObject, SphereTreeNode<GameObject>> _objectToNode = new Dictionary<GameObject, SphereTreeNode<GameObject>>();

        public SceneTree() { }
        static SceneTree() { }

        public GameObjectRayHit RaycastMeshObject(Ray ray, GameObject gameObject) { return default; }
        public GameObjectRayHit RaycastSpriteObject(Ray ray, GameObject gameObject) { return default; }
        public bool RaycastAll(Ray ray, SceneRaycastPrecision raycastPresicion, List<GameObjectRayHit> hits) { return default; }
        public bool OverlapBox(OBB obb, List<GameObject> gameObjects) { return default; }
        public bool IsObjectRegistered(GameObject gameObject) { return default; }
        public bool RegisterObject(GameObject gameObject) { return default; }
        public bool UnregisterObject(GameObject gameObject) { return default; }
        public void OnObjectTransformChanged(Transform objectTransform) { }
        public void RemoveNodesWithNullObjects() { }
        public void DebugDraw() { }
        private bool CanRegisterObject(GameObject gameObject) { return default; }
    }
}
