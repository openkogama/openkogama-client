using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class MaterialsController : MonoBehaviour, IMaterialClicked, IHandleMaterial
{
    [SerializeField]
    private InventoryController inventoryControllerPrefab;
    [SerializeField]
    private DesktopCubeModelingController desktopCubeModelingControllerPrefab;
    [SerializeField]
    private int numberOfSlotsPrPage;
    [SerializeField]
    private MaterialViewItem materialViewItemPrefab;
    public UnityAction<byte> materialChange;
    public UnityAction materialsPop;
    protected CubeModelingStateMachine cubeModelingStateMachine;
    protected DesktopCubeModelingController desktopCubeModelingController;
    private TabState tab;
    private InventoryController inventoryController;

    public MaterialsController() { }

    public void Initialize(CubeModelingStateMachine cubeModelingStateMachine) { }
    public virtual Transform SetActive() { return default; }
    public void Push(UIPushOption pushOption, UnityAction onPop) { }
    public virtual void OnMaterialChanged(byte id) { }
    public void ShowMaterialInventory() { }
    public void ShowMaterialInventoryFirstPage() { }
    public void OnMaterialClicked(byte materialID) { }
    private void ShowInventory(UIPushOption pushOption, int page = 1) { }
    public void PageTurned(int dir) { }
    public void UpdateContent() { }
    private void InitializeMaterialInventoryData() { }
    private void OnPop() { }
}
