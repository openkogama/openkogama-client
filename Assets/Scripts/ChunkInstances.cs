using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MV.WorldObject;
using UnityEngine;

public class ChunkInstances : IEnumerator, IEnumerable
{
    private Dictionary<IntVector, ChunkInstanceVariables> chunkInstances = new Dictionary<IntVector, ChunkInstanceVariables>();

    public int Count => chunkInstances.Count;
    public object Current => chunkInstances.GetEnumerator().Current;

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

    public void Add(object sender, IntVector intVector, ChunkInstanceVariables chunkInstanceVariables)
    {
        chunkInstances.Add(intVector, chunkInstanceVariables);
        if (Changed != null)
        {
            Changed(sender, new ChunkInstancesChanged(ChunkInstancesChanged.ChangeType.Added, intVector));
        }
    }

    public void SetTransparent(bool t)
    {
        foreach (IntVector key in chunkInstances.Keys.ToList())
        {
            ChunkInstanceVariables value = chunkInstances[key];
            if (value.transparent != t)
            {
                value.transparent = t;
                chunkInstances[key] = value;
                if (Changed != null)
                {
                    Changed(this, new ChunkInstancesChanged(t ? ChunkInstancesChanged.ChangeType.Transparent : ChunkInstancesChanged.ChangeType.NotTransparent, key));
                }
            }
        }
    }

    public void Remove(IntVector intVector)
    {
        chunkInstances.Remove(intVector);
        if (Changed != null)
        {
            Changed(this, new ChunkInstancesChanged(ChunkInstancesChanged.ChangeType.Removed, intVector));
        }
    }

    public bool Contains(IntVector intVector)
    {
        return chunkInstances.ContainsKey(intVector);
    }

    public bool TryGetValue(IntVector intVector, out ChunkInstanceVariables gameObject)
    {
        return chunkInstances.TryGetValue(intVector, out gameObject);
    }

    public ChunkInstanceVariables GetChunk(IntVector intVector)
    {
        return chunkInstances[intVector];
    }

    public void Clear()
    {
        chunkInstances.Clear();
        if (Changed != null)
        {
            Changed(this, new ChunkInstancesChanged(ChunkInstancesChanged.ChangeType.Clear, IntVector.One));
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return chunkInstances.GetEnumerator();
    }

    public bool MoveNext()
    {
        return chunkInstances.GetEnumerator().MoveNext();
    }

    public void Reset()
    {
        ((IEnumerator)chunkInstances.GetEnumerator()).Reset();
        chunkInstances.GetEnumerator().MoveNext();
    }

    public string Guids()
    {
        return chunkInstances.Aggregate("", (string current, KeyValuePair<IntVector, ChunkInstanceVariables> keyValuePair) => current + keyValuePair.Value.guid + ";");
    }
}
