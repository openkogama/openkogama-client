using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class Object2ObjectSnapData
    {
        private GameObject _gameObject;
        private AABB[] _snapAreaBounds;
        private BoxFaceAreaDesc[] _snapAreaDesc;
        private List<Vector3> _vertsBuffer = new List<Vector3>();

        public Object2ObjectSnapData() { }

        public bool Initialize(GameObject gameObject) { return default; }
        public BoxFaceAreaDesc GetWorldSnapAreaDesc(BoxFace boxFace) { return default; }
        public List<OBB> GetAllWorldSnapAreaBounds() { return default; }
        public OBB GetWorldSnapAreaBounds(BoxFace boxFace) { return default; }
        private List<AABB> BuildVertOverlapAABBs(GameObject gameObject, Sprite sprite, RTMesh rtMesh) { return default; }
    }
}
