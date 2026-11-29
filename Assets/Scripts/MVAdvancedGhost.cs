using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

public class MVAdvancedGhost : MVBlueprintBase, IGameStateControllerSubscriber, ITeamInteractorNPC, IHealRayAttachementObject
{
    private AdvancedGhostBehaviour advancedGhostBehaviour;
    private ClientSideNPCInteractable interactable;
    private AdvancedGhostCubeModelWrapper editableCubeModelWrapper;
    private AdvancedGhostIcon advancedGhostIcon;
    private GameObject attachmentObject;
    private AdvancedGhostObject advGhostObject;
    private ClientSideNPCInteractionHandler interactionHandler;
    private const float deathExplosionDamageValue = 20f;
    private const float deathExplosionRadius = 5f;
    private const float deathExplosionImpulse = 1000f;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    private MVTeam Team { get => default; }
    public override Vector3 WorldPivot { get => default; }

    public MVAdvancedGhost(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private new void OnPositionChanged(MVWorldObjectClient arg0, PositionChangedEventArgs positionChangedEventArgs) { }
    private void SetupEditorIcon(MVCubeModelBase cubeModelBody, bool enableCulling) { }
    public override void InitializeInventory() { }
    private void SetGameMode(bool isPlayMode) { }
    public override bool OnEnterObject(EditorStateMachine e) { return default; }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public override void Select(Color color) { }
    public override void DeSelect() { }
    public override void Destroy() { }
    public override Vector3 GetTargetPosition() { return default; }
    private void ReceiveDamage(float amount, MVPlayer damageDealer, PlayerKilledByType damageType) { }
    private void RecieveHealing(float amount, MVPlayer damageDealer) { }
    public override void Reset() { }
    public bool IsOnSameTeam(MVTeam team) { return default; }
    public override void OnDataUpdate() { }
    private void SetTeam(MVTeam team) { }
    private void SetTeam_Edit(MVTeam team) { }
    public void GameStateChanged(UpdateCondition condition) { }
    public GameObject GetHealRayAttachmentObject() { return default; }
}
