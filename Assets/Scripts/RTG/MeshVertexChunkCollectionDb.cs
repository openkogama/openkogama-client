using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class MeshVertexChunkCollectionDb : Singleton<RTG.MeshVertexChunkCollectionDb>
    {
        private Dictionary<Mesh, MeshVertexChunkCollection> _meshToVChunkCollection = new Dictionary<Mesh, MeshVertexChunkCollection>();

        public MeshVertexChunkCollection this[Mesh mesh] { get => default; }

        public MeshVertexChunkCollectionDb() { }

        public void SetMeshDirty(Mesh mesh) { }
        public bool HasChunkCollectionForMesh(Mesh mesh) { return default; }
        private bool CreateMeshVertChunkCollection(Mesh mesh) { return default; }
    }
}
