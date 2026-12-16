using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class PickColorCursor
{
    private readonly CellCursor paintCursor;
    private bool flashing;
    private float flashingTime;
    private bool currentMaterial = true;

    public PickColorCursor(Vector3[] cubeCorners)
    {
        paintCursor = new CellCursor(1, 0.03f, PrefabPool.Instance.CellCursorMaterial, 1f, cubeCorners);
    }

    public void UpdateCursor(CubePickingInfo selectedCube, MVCubeModelBase targetCubeModel, bool allowedMaterial)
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
        if (selectedCube == null)
        {
            paintCursor.Active = false;
            return;
        }
        paintCursor.Active = true;
        if (allowedMaterial != currentMaterial)
        {
            paintCursor.ChangeMaterial(allowedMaterial ? PrefabPool.Instance.CellCursorMaterial : PrefabPool.Instance.CellCursorErrorMaterial);
            currentMaterial = allowedMaterial;
        }
        paintCursor.GetCellCursor(selectedCube.iLocalPos).SetCursorCube(selectedCube.iLocalPos, targetCubeModel.GameObject);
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
        Dictionary<object, object> dictionary = new Dictionary<object, object>();
        dictionary.Add((byte)1, TM._("Unlock this material in order to edit it"));
        dictionary.Add((byte)2, NotificationLifetime.Low);
        if (NotificationsManager.Initialized)
        {
            NotificationsManager.ActiveInstance.InstantiateNotification(NotificationType.ModalNotification, dictionary);
        }
    }
}
