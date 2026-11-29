using System;
using UnityEngine;

public class PaintCursor
{
    private readonly CellCursor paintCursor;
    private bool flashing;
    private float flashingTime;

    public PaintCursor(Vector3[] cubeCorners) { }

    public void UpdateCursor(CubePickingInfo selectedCube, MVCubeModelBase targetCubeModel, bool isPainting) { }
    public void Remove() { }
    public void UnlockMaterialToRemove() { }
}
