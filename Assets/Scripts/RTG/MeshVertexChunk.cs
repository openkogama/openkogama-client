using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class MeshVertexChunk : IEnumerable<Vector3>
    {
        private List<Vector3> _modelSpaceVerts;
        private AABB _modelSpaceAABB;
        private Mesh _mesh;

        public Vector3 this[int vertexIndex] { get => default; }
        public Mesh Mesh { get => default; }
        public int VertexCount { get => default; }
        public AABB ModelSpaceAABB { get => default; }

        public MeshVertexChunk(List<Vector3> modelSpaceVerts, Mesh mesh) { }

        public IEnumerator<Vector3> GetEnumerator() { return default; }
        IEnumerator IEnumerable.GetEnumerator() { return default; }
        public Vector3 GetWorldVertClosestToScreenPt(Vector2 screenPoint, Matrix4x4 worldMtx, Camera camera) { return default; }
    }
}
