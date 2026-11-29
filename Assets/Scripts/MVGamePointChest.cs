using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class MVGamePointChest : MVGamePointRewardLogicObject
{
    private static readonly UseGUIResult purchaseOptions;
    private bool canRespawn;
    private int respawnTime;
    private float pickUpTime;
    private const string respawnString = "respawnTime";
    private const string gamePointAwardedString = "gamePointAmount";
    private GamePointChestClientState state;
    private UseInteractor useInteractor;
    private MVGamePointChestObject chestObject;
    private const int gamePointAmountSettingDefaultValue = 30;
    private int gamePointsRewarded;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public override bool Visible { get => default; set { } }

    public enum GamePointChestClientState
    {
        Closed = 0,
        Opening = 1,
        Open = 2
    }

    public MVGamePointChest(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }
    static MVGamePointChest() { }

    public override void Initialize() { }
    private void SetupUseInteractor() { }
    private void UpdateGamePointsRewardedAmount() { }
    private void UpdateChestSize() { }
    private void UpdateCanRespawn(Dictionary<object, object> newData) { }
    private bool HandleDifferentChestSizeStages(float percentage) { return default; }
    public override void OnDataUpdate() { }
    public override void InitializeInventory() { }
    protected override void OnUpdate() { }
    public bool IsUsable(int id, MVInteractableBase avatarInteractable) { return default; }
    private bool OpenChest(int instigatorID) { return default; }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    public override void Reset() { }
    private void OnWinningConditionFulfilled(IWinningCondition winningCondition) { }
    private void SetToClosed() { }
    private void HandleStandaloneDisabling() { }
    private void Disable() { }
    public override MVWorldObjectClient Clone(int ownerActorNumber, int cloneGroupId, CloneBookkeeping cloneBookkeeping, Dictionary<int, MVWorldObjectClient> worldObjects, Dictionary<int, RuntimePrototypeCubeModel> prototypes) { return default; }
    public override MVWorldObject DeepCopy() { return default; }
    public override void Destroy() { }
    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
}
