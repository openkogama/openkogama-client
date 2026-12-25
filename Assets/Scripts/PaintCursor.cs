using System;
using UnityEngine;

public class PaintCursor
{
    private readonly CellCursor paintCursor;
    private bool flashing;
    private float flashingTime;

    public PaintCursor(Vector3[] cubeCorners)
    {
        paintCursor = new CellCursor(1, 0.03f, PrefabPool.Instance.CellCursorMaterial, 1f, cubeCorners);
    }

    public void UpdateCursor(CubePickingInfo selectedCube, MVCubeModelBase targetCubeModel, bool isPainting)
    {
        if (flashing)
        {
            if (flashingTime > 0f)
            {
                flashingTime -= 0.01f;
            }
            else
            {
                flashing = false;
                paintCursor.ChangeMaterial(PrefabPool.Instance.CellCursorMaterial);
            }
        }
        if (selectedCube != null)
        {
            paintCursor.Active = true;
            paintCursor.SetCursor(selectedCube.iLocalPos, targetCubeModel.GameObject);
            if (isPainting)
            {
                MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.ActivateLaserForDuration(0.5f);
            }
            MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.UpdatePosition(selectedCube.point);
        }
        else
        {
            paintCursor.Active = false;
        }
    }

    public void Remove()
    {
        paintCursor.Remove();
    }

    public void UnlockMaterialToRemove()
    {
        flashingTime = 1f;
        flashing = true;
        paintCursor.ChangeMaterial(PrefabPool.Instance.CellCursorErrorMaterial);
        ModelCursor.ShowUnlockMaterialNotification();
    }
}
