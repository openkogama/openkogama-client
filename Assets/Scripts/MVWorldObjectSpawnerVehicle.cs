using System;
using System.Collections.Generic;
using UnityEngine;

public class MVWorldObjectSpawnerVehicle : MVWorldObjectSpawner
{
    private CullingSubscriberBase cullingSubscriberBase;
    private GameObject lodGameObject;
    private GameObject groundAura;
    private bool initFlag;
    private GreyOutObjectScript pickupItemObjectScript;
    private SpawnerObject spawnerObject;

    public int SpawnWorldObjectID { get => default; }

    public MVWorldObjectSpawnerVehicle(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    public override void OnDataUpdate() { }
    public override void Destroy() { }
    public override void Initialize() { }
    protected void SetupCulling() { }
    private new void OnPositionChanged(MVWorldObjectClient arg0, PositionChangedEventArgs positionChangedEventArgs) { }
    protected virtual void OnStateChanged(CullingGroupEvent cullingGroupEvent) { }
    public override void InitializeInventory() { }
    private void InitializeCommon() { }
    public override void SetupTierInventory() { }
    protected override void OnSpawnStateChange(SpawnState spawnState) { }
    public override void Select(Color color) { }
    protected override bool CheckCanUse(int woId, MVInteractableBase avatarInteractable) { return default; }
    protected override bool Use(int userWoID) { return default; }
    public override bool OnEnterObject(EditorStateMachine e) { return default; }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
    public override bool CompareWithKoGaMaPackage(MVWorldObjectClient wo, KoGaMaPackageClient koGaMaPackageClient, ref int insertedByProfileId) { return default; }
}
