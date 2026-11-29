using System;
using MV.WorldObject;
using UnityEngine;

public class SprayCursor
{
    private CellCursor sprayCursor;
    private float addCubeTime;
    private float addCubeLaserOnTime;

    public SprayCursor(Vector3[] cubeCorners) { }

    public void UpdateCursor(CubePickingInfo selectedCube, MVCubeModelBase targetCubeModel, bool addCube) { }
    public void Remove() { }
    private IntVector FaceToOffset(Face face) { return default; }
    public void UnlockMaterialToRemove() { }
}
