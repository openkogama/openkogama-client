using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EditorWorldObjectCreation : MonoBehaviour, ICloneHandler, IAddItemFromInventory, ICreateNewPrototype, IChangePrototypeScale
{
    [SerializeField]
    private ThemeRepository themeRepository;
    private EditorStateMachine esm;

    public EditorWorldObjectCreation() { }

    public void Initialize(EditorStateMachine esm) { }
    public void Clone(MVWorldObjectClient original, bool cloneToRoot, bool setAsPreviewItem, bool goToInsert = false) { }
    public void OnAddItemFromInventory(InventoryItem item) { }
    private static KoGaMaPackageClient GetKoGaMaPackageFromItem(InventoryItem item) { return default; }
    public void OnAddNewPrototype(string name, float scale) { }
    private void CloneWorldObjectTreeResponseHandler(object sender, CloneWorldObjectTreeResponseEventArgs e) { }
    private bool ValidateAddItemFromInventory(KoGaMaPackageClient package) { return default; }
    private bool IsItemAnAllowedWinningCondition(MVWorldObjectClient worldObject) { return default; }
    private bool IsWinningConditionPlaceable<T>() where T : WinningCondition { return default; }
    private List<MVWorldObjectClient> GetPlacedWinningConditions() { return default; }
    private void WOCM_InitializedGameQueryData(object sender, InitializedGameQueryDataEventArgs e) { }
    public void OnChangePrototypeScale(int worldId, float scale) { }
}
