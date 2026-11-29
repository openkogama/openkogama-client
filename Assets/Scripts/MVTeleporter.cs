using System;
using System.Collections.Generic;
using UnityEngine;

public class MVTeleporter : MVLogicObject
{
    private const UseGUIResult purchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    private List<int> avatarIgnoreList;
    private MVTeleporterObject teleportObject;
    private TeleportAvatar teleportAvatarPrefab;
    private MVTeleporter target;
    private UseInteractor useInteractor;
    private bool isDestroyed;

    public override Vector3 InputConnectorOffset { get => default; }
    public override Vector3 ObjectConnectorOffset { get => default; }
    public override Quaternion ObjectConnectorRotation { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    public override bool HasObjectConnector { get => default; }
    protected override bool HasVisualsInPlaymode { get => default; }
    public MVTeleporter Target { set { } }

    public MVTeleporter(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void InitializeInventory() { }
    private void SetupUseInteractor() { }
    public override void OnDataUpdate() { }
    public override bool Delete(MVWorldObjectClientManager worldObjectClientManager, ref string errorText) { return default; }
    public override bool ValidateObjectLinkTarget(MVWorldObjectClient wo) { return default; }
    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    private bool DoTeleport(int instigatorWOID) { return default; }
    private void triggerBoxEvents_TriggerExit(object sender, TriggerEventArgs e) { }
    public override void Destroy() { }
}
