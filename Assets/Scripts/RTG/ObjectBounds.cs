using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class ObjectBounds
    {
        private static QueryConfig _defaultQConfig;

        public static QueryConfig DefaultQConfig { get => default; }

        public struct QueryConfig
        {
            public GameObjectType ObjectTypes;
            public Vector3 NoVolumeSize;
        }

        static ObjectBounds() { }

        public static Rect CalcScreenRect(GameObject gameObject, Camera camera, QueryConfig queryConfig) { return default; }
        public static OBB CalcSpriteWorldOBB(GameObject gameObject) { return default; }
        public static AABB CalcSpriteWorldAABB(GameObject gameObject) { return default; }
        public static AABB CalcSpriteModelAABB(GameObject spriteObject) { return default; }
        public static OBB GetMeshWorldOBB(GameObject gameObject) { return default; }
        public static AABB GetMeshWorldAABB(GameObject gameObject) { return default; }
        public static AABB CalcObjectCollectionWorldAABB(IEnumerable<GameObject> gameObjectCollection, QueryConfig queryConfig) { return default; }
        public static AABB CalcHierarchyCollectionWorldAABB(IEnumerable<GameObject> roots, QueryConfig queryConfig) { return default; }
        public static OBB CalcHierarchyWorldOBB(GameObject root, QueryConfig queryConfig) { return default; }
        public static AABB CalcHierarchyWorldAABB(GameObject root, QueryConfig queryConfig) { return default; }
        public static OBB CalcWorldOBB(GameObject gameObject, QueryConfig queryConfig) { return default; }
        public static AABB CalcWorldAABB(GameObject gameObject, QueryConfig queryConfig) { return default; }
        public static AABB CalcMeshWorldAABB(GameObject gameObject) { return default; }
        public static AABB CalcHierarchyModelAABB(GameObject root, QueryConfig queryConfig) { return default; }
        public static AABB CalcMeshModelAABB(GameObject gameObject) { return default; }
        public static AABB CalcModelAABB(GameObject gameObject, QueryConfig queryConfig, GameObjectType objectType) { return default; }
    }
}
