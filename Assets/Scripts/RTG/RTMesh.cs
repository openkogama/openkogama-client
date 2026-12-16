using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTMesh
    {
        private Mesh _unityMesh;
        private Vector3[] _vertices;
        private int[] _vertIndices;
        private int _numTriangles;
        private AABB _aabb;
        private MeshTree _meshTree;

        public int NumTriangles => _numTriangles;
        public Mesh UnityMesh => _unityMesh;
        public AABB AABB { get => default; }
        public bool IsTreeBuilt => _meshTree.IsBuilt;

        public RTMesh(Mesh unityMesh) { }

        public static RTMesh Create(Mesh unityMesh) { return default; }

        public void BuildTree()
        {
            _meshTree.Build();
        }

        public void SetDirty() { }
        public MeshTriangle GetTriangle(int triangleIndex) { return default; }
        public MeshRayHit Raycast(Ray ray, Matrix4x4 meshTransform) { return default; }
        public bool OverlapVerts(OBB obb, Transform meshObjectTransform, List<Vector3> verts) { return default; }
        public bool OverlapModelVerts(OBB modelOBB, List<Vector3> verts) { return default; }
        public bool OverlapModelVerts(AABB modelAABB, List<Vector3> verts) { return default; }
        public void DebugDrawTree() { }
    }
}
