using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class MVBody : MVBlueprintBase, IWorldObjectWithModelingConstraint
{
    private BodyAccessoriesController bodyAccessoriesController;
    private BodyAccessoriesController previewBodyAccessoriesController;
    private bool collidersEnabled;
    private bool shadowVisible;
    private bool visible;
    private bool forceHidden;
    private MVBodyObject bodyObject;
    private Dictionary<int, IModelingConstraint> constraints;
    private List<Renderer> renderers;
    private List<Collider> colliders;
    private List<MVCubeModelInstance> attachedPartModels;
    private bool initialized;
    private bool hasAvatarBeenAttached;
    private Vector3 modelScale;
    private BodyClone bodyClone;

    public string LayerToSetTo { private get; set; }
    public BoneAnimation Animation { get => default; }
    public bool IsPlayerBody { get => default; }
    public BodyData BodyData { get => default; }
    public List<MVCubeModelInstance> AttachedParts { get => default; }
    public AvatarBlobShadowController BlobShadow { get => default; }
    public new bool Visible { get => default; set { } }
    public bool ForceHidden { get => default; set { } }
    public bool ShadowVisible { get => default; set { } }
    private bool CollidersEnabled { get => default; set { } }
    public bool AccessoryMoveOverride { get => default; set { } }

    public MVBody(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public bool IsAccessorySlotOccupied(AccessorySlotType accessorySlotType) { return default; }
    public float GetAccessoryOffset(AccessorySlotType slot) { return default; }
    public void ApplyAccessoryOffset(float yOffset, AccessorySlotType slot) { }
    public float GetAccessoryScale(AccessorySlotType slot) { return default; }
    public void ApplyAccessorySize(float size, AccessorySlotType slot) { }
    public bool IsAccessoryEquipped(int streamingAssetId) { return default; }
    public GameObject CreateClone(bool enableAllRenderers = false, bool hideEquippedItem = false) { return default; }
    public void DestroyClone() { }
    public void PreviewAccessory(AccessoryDataClient viewItem) { }
    public void EndPreviewAccessory() { }
    private void UpdateBodyClone(Dictionary<object, object> accessoryData) { }
    public void SyncOffset(AccessorySlotType slot, float offset) { }
    public void SyncScale(AccessorySlotType slot, float scale) { }
    public override void Initialize() { }
    public void InitializeHealth(float currentHealthAmount) { }
    public void InitializeShield(float currentShieldAmount) { }
    public void UpdateBlinking() { }
    public override void InitializeInventory() { }
    public override void Destroy() { }
    public void Attach(MVAvatar mvAvatar, bool isLocal) { }
    public void Detach() { }
    public void StartBlinking(BlinkType type, float duration) { }
    public void StopBlinking(BlinkType type) { }
    public void ToggleBlinking(bool shouldShowBlinking) { }
    public GameObject CopyByValue() { return default; }
    private void CopyMaterialsByValue(GameObject bodyCloneGO) { }
    private void InitializeCommon() { }
    private void RefreshAccessories() { }
    private Dictionary<object, object> GetAccessoryData() { return default; }
    private void UpdateVisibility() { }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public override MVWorldObjectClient Clone(int ownerActorNumber, int cloneGroupId, CloneBookkeeping cloneBookkeeping, Dictionary<int, MVWorldObjectClient> worldObjects, Dictionary<int, RuntimePrototypeCubeModel> prototypes) { return default; }
    public IModelingConstraint GetModelConstaint(MVCubeModelInstance cubeModel) { return default; }
    public override void OnDataUpdate() { }
    public void OnAnimationUpdate(object newAnimationData) { }
    public void OnHealthUpdate(object newHealthData) { }
    public void OnShieldUpdate(object newShieldData) { }
    public void EnableBodyBlinker() { }
    public void DisableBodyBlinker() { }
    public void StartAnimation(string newAnimation) { }
    public MVCubeModelInstance GetBodyPart(string part) { return default; }
    private void AttachCubes() { }
    private void AttachCube(string boneName) { }
    private void AlignModel(string boneName, Transform bone, GameObject model) { }
}
