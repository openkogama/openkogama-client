using System;
using UnityEngine;

public class DeleteCursor
{
    private readonly CellCursor deleteCursor;
    private const float DeleteCubeLaserOnTime = 0.2f;

    public DeleteCursor(Vector3[] cubeCorners)
    {
        deleteCursor = new CellCursor(1, 0.03f, PrefabPool.Instance.CellCursorErrorMaterial, 1f, cubeCorners);
    }

    public void UpdateCursor(CubePickingInfo selectedCube, MVCubeModelBase targetCubeModel, bool deletedCube) { }

    public void Remove()
    {
        deleteCursor.Remove();
    }

    public void UnlockMaterialToRemove() { }
}
