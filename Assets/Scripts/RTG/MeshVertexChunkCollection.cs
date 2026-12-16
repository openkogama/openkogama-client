using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class MeshVertexChunkCollection : IEnumerable<RTG.MeshVertexChunk>
    {
        private Mesh _mesh;
        private List<MeshVertexChunk> _vertexChunks = new List<MeshVertexChunk>();

        public MeshVertexChunk this[int chunkIndex] { get => default; }
        public int Count { get => default; }

        private struct VertexChunkIndices
        {
            private int _XIndex;
            private int _YIndex;
            private int _ZIndex;

            public int XIndex => _XIndex;
            public int YIndex => _YIndex;
            public int ZIndex => _ZIndex;

            public VertexChunkIndices(int xIndex, int yIndex, int zIndex) : this() { }
        }

        public MeshVertexChunkCollection() { }

        public IEnumerator<MeshVertexChunk> GetEnumerator() { return default; }
        IEnumerator IEnumerable.GetEnumerator() { return default; }
        public List<MeshVertexChunk> GetWorldChunksHoveredByPoint(Vector3 hoverPoint, Matrix4x4 worldMtx, Camera camera) { return default; }
        public MeshVertexChunk GetWorldVertChunkClosestToScreenPt(Vector2 screenPoint, Matrix4x4 worldMtx, Camera camera) { return default; }
        public bool FromMesh(Mesh mesh) { return default; }
    }
}
