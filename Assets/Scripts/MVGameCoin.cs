using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class MVGameCoin : MVLogicObject
{
    private MVGameCoinObject pickupObject;
    private UseInteractor useInteractor;
    private GameCoinClientState state;
    private bool isVisible;
    private float pickedUpStateDuration;
    private float reshowingStateDuration;
    private float pickedUpTime;
    private const UseGUIResult purchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }

    public enum GameCoinClientState
    {
        Visible = 0,
        PickedUp = 1,
        ReShowing = 2,
        Invisible = 3
    }

    public MVGameCoin(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void SetupUserInteractor() { }
    public override void OnDataUpdate() { }
    public override MVWorldObjectClient Clone(int ownerActorNumber, int cloneGroupId, CloneBookkeeping cloneBookkeeping, Dictionary<int, MVWorldObjectClient> worldObjects, Dictionary<int, RuntimePrototypeCubeModel> prototypes) { return default; }
    public override MVWorldObject DeepCopy() { return default; }
    public override void Destroy() { }
    private void SetVisible() { }
    public virtual bool OnPickup(int instigatorID) { return default; }
    public bool IsCoinTakeable(int woId, MVInteractableBase avatarInteractable) { return default; }
    public override void Reset() { }
    protected override void OnUpdate() { }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    private void OnWinningConditionFulfilled(IWinningCondition winningCondition) { }
}
