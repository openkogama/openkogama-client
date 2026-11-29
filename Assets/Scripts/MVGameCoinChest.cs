using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class MVGameCoinChest : MVLogicObject
{
    private const UseGUIResult purchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    private GameCoinChestClientState state;
    private int instigator;
    private UseInteractor useInteractor;
    private MVGameCoinChestObject chestObject;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override bool Visible { get => default; set { } }

    private enum GameCoinChestClientState
    {
        Closed = 0,
        Opening = 1,
        Open = 2
    }

    public MVGameCoinChest(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void SetupUseInteractor() { }
    public override void OnDataUpdate() { }
    public override void InitializeInventory() { }
    protected override void OnUpdate() { }
    public bool IsUsable(int woId, MVInteractableBase avatarInteractable) { return default; }
    private bool OpenChest(int instigatorID) { return default; }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    public override void Reset() { }
    private void DoOpen() { }
    public override MVWorldObjectClient Clone(int ownerActorNumber, int cloneGroupId, CloneBookkeeping cloneBookkeeping, Dictionary<int, MVWorldObjectClient> worldObjects, Dictionary<int, RuntimePrototypeCubeModel> prototypes) { return default; }
    public override MVWorldObject DeepCopy() { return default; }
    public override void Destroy() { }
    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
}
