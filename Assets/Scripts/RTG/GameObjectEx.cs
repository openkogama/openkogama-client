using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class GameObjectEx
    {
        private static List<Transform> _transformsChildren = new List<Transform>();

        static GameObjectEx() { }

        public static List<GameObject> GetRoots(IEnumerable<GameObject> gameObjects) { return default; }
        public static void FilterParentsOnly(IEnumerable<GameObject> gameObjects, List<GameObject> parents) { }
        public static List<GameObject> FilterParentsOnly(IEnumerable<GameObject> gameObjects) { return default; }

        public static void SetStatic(this GameObject gameObject, bool isStatic, bool affectChildren) { }
        public static bool IsRTGAppObject(this GameObject gameObject) { return default; }
        public static GameObjectType GetGameObjectType(this GameObject gameObject) { return default; }
        public static bool HierarchyHasMesh(this GameObject root) { return default; }
        public static bool HierarchyHasSprite(this GameObject root) { return default; }
        public static bool HierarchyHasObjectsOfType(this GameObject root, GameObjectType typeFlags) { return default; }
        public static List<GameObject> GetMeshObjectsInHierarchy(this GameObject root) { return default; }
        public static List<GameObject> GetSpriteObjectsInHierarchy(this GameObject root) { return default; }
        public static void SetHierarchyWorldScaleByPivot(this GameObject root, Vector3 worldScale, Vector3 pivotPoint) { }
        public static List<GameObject> GetAllChildren(this GameObject gameObject) { return default; }
        public static List<GameObject> GetAllChildrenAndSelf(this GameObject gameObject) { return default; }
        public static void GetAllChildrenAndSelf(this GameObject gameObject, List<GameObject> childrenAndSelf) { }

        public static Mesh GetMesh(this GameObject gameObject)
        {
            MeshFilter component = gameObject.GetComponent<MeshFilter>();
            if (component != null && component.sharedMesh != null)
            {
                return component.sharedMesh;
            }
            SkinnedMeshRenderer component2 = gameObject.GetComponent<SkinnedMeshRenderer>();
            if (component2 != null && component2.sharedMesh != null)
            {
                return component2.sharedMesh;
            }
            return null;
        }

        public static Renderer GetMeshRenderer(this GameObject gameObject) { return default; }
        public static Sprite GetSprite(this GameObject gameObject) { return default; }
    }
}
