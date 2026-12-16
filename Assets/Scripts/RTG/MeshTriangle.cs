using System;
using UnityEngine;

namespace RTG
{
    public class MeshTriangle
    {
        private Vector3[] _vertices;
        private Vector3 _normal;
        private int _triangleIndex;
        private int[] _vertIndices;

        public int TriangleIndex => _triangleIndex;
        public Vector3[] Vertices { get => default; }
        public Vector3 Vertex0 { get => default; }
        public Vector3 Vertex1 { get => default; }
        public Vector3 Vertex2 { get => default; }
        public Vector3 Normal { get => default; }
        public int[] VertIndices { get => default; }
        public int VertIndex0 => _vertIndices[0];
        public int VertIndex1 => _vertIndices[1];
        public int VertIndex2 => _vertIndices[2];

        public MeshTriangle(Vector3[] vertices, int triangleIndex, int vertIndex0, int vertIndex1, int vertIndex2) { }

        public int GetVertIndex(int arrayIndex) { return default; }
    }
}
