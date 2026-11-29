using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class MaterialsControllerEditMode : MaterialsController, IHandleCubeModelEdit
{
    [SerializeField]
    private CreateCubeModelController createCubeModelController;
    [SerializeField]
    private DesktopCubeModelingController desktopCubeModelingControllerEditCubeModelPrefab;
    public static byte targetMaterial;
    private DesktopCubeModelingController desktopCubeModelingControllerEditMode;
    private UnityAction closeCallback;
    private byte prevMaterial;

    public Transform CubeModelingControllerTransform { get => default; }

    public MaterialsControllerEditMode() { }

    private void OnEnable() { }
    public override Transform SetActive() { return default; }
    public void Open(UnityAction closeCallback) { }
    public override void OnMaterialChanged(byte id) { }
    public void Close() { }
    private void PlayModeToggleOverwrite() { }
    private new void OnPop() { }
}
