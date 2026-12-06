using System;
using MV.WorldObject;
using UnityEngine;

public struct MVTerrainLOD
{
    public IntVector localPos;
    public Vector3 worldPos;

    public MVTerrainLOD(IntVector localPos, Vector3 worldPos)
    {
        this.localPos = localPos;
        this.worldPos = worldPos;
    }
}
