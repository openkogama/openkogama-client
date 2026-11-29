using System;
using UnityEngine;

public class DeleteCursor
{
    private readonly CellCursor deleteCursor;
    private const float DeleteCubeLaserOnTime = 0.2f;

    public DeleteCursor(Vector3[] cubeCorners) { }

    public void UpdateCursor(CubePickingInfo selectedCube, MVCubeModelBase targetCubeModel, bool deletedCube) { }
    public void Remove() { }
    public void UnlockMaterialToRemove() { }
}
