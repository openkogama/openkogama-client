using System;
using System.Collections;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class ChunkInstances : IEnumerator, IEnumerable
{
    private readonly Dictionary<IntVector, ChunkInstanceVariables> chunkInstances;

    public int Count { get => default; }
    public object Current { get => default; }

    public event EventHandler<ChunkInstancesChanged> Changed;

    public struct ChunkInstanceVariables
    {
        public Guid guid;
        public GameObject gameObject;
        public BoxCollider collider;
        public MeshRenderer renderer;
        public MeshFilter filter;
        public bool transparent;
    }

    public ChunkInstances() { }

    public void Add(object sender, IntVector intVector, ChunkInstanceVariables chunkInstanceVariables) { }
    public void SetTransparent(bool t) { }
    public void Remove(IntVector intVector) { }
    public bool Contains(IntVector intVector) { return default; }
    public bool TryGetValue(IntVector intVector, out ChunkInstanceVariables gameObject) { gameObject = default; return default; }
    public ChunkInstanceVariables GetChunk(IntVector intVector) { return default; }
    public void Clear() { }
    IEnumerator IEnumerable.GetEnumerator() { return default; }
    public bool MoveNext() { return default; }
    public void Reset() { }
    public string Guids() { return default; }
}
