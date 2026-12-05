using System;
using UnityEngine;
using Object = UnityEngine.Object;

public struct SharedMeshData
{
    public Mesh mesh;
    public Material material;

    public SharedMeshData(Mesh mesh) : this() { }

    public void SetToMesh(ref Mesh mesh, ref Material material)
    {
        mesh = this.mesh;
        material = this.material;
    }

    public void Destroy()
    {
        Object.Destroy(mesh);
    }
}
