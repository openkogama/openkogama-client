using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class ObjectVertexCollect
    {
        private static List<Vector3> _hierarchyVertsCollectBuffer = new List<Vector3>();

        static ObjectVertexCollect() { }

        public static List<Vector3> CollectModelSpriteVerts(Sprite sprite, AABB collectAABB) { return default; }
        public static List<Vector3> CollectWorldSpriteVerts(Sprite sprite, Transform spriteTransform, OBB collectOBB) { return default; }
        public static List<Vector3> CollectHierarchyVerts(GameObject root, BoxFace collectFace, float collectBoxScale, float collectEps) { return default; }
    }
}
