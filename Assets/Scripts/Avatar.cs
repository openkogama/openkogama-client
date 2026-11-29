using System;
using System.Collections.Generic;
using UnityEngine;
using WorldObjectTypes.Avatar.Shared;

public class Avatar : MonoBehaviour, IBulletImpactVisualizer, IMovable
{
    public MVAvatar mvAvatar;
    private bool isLocal;
    private Dictionary<AvatarModifierPackageType, AvatarModifier> modifiers;
    private Dictionary<AvatarModifierPackageType, byte> currentModifierByteState;
    private byte[] modifierEffectCount;
    private InteractionDataHandlerBase interactionDataHandler;
    private Collider avatarCollider;
    [SerializeField]
    private AvatarLevelUp avatarLevelUp;
    [SerializeField]
    private AvatarFader avatarFader;
    [SerializeField]
    public GameObject root;
    [SerializeField]
    private AvatarBulletImpactVisualizer bulletImpactVisualizer;
    [SerializeField]
    private WaterSplashComponent waterSplashComponent;
    [SerializeField]
    private AvatarEnabledChangeHandler enabledChangeHandler;
    [SerializeField]
    protected AvatarUIHandler avatarUIHandler;
    [SerializeField]
    private ChatAnchor chatBubbleAnchor;
    [SerializeField]
    private AvatarPaused avatarPaused;

    public bool IsLocal { get => default; }
    public InteractionDataHandlerBase InteractionDataHandlerBase { get => default; }
    public Collider Collider { get => default; }
    public AvatarFader AvatarFader { get => default; }
    public AvatarEnabledChangeHandler EnabledChangeHandler { get => default; }
    public AvatarUIHandler AvatarUIHandler { get => default; }
    public ChatAnchor ChatBubbleAnchor { get => default; }
    public Vector3 Velocity { get => default; }
    public Bounds Bounds { get => default; }
    public Vector3 Position { get => default; }

    public Avatar() { }

    public virtual void Initialize(MVAvatar mvAvatar, bool isLocal) { }
    public void UpdateModifiers(Dictionary<object, object> newModifiers) { }
    public void OnEnterVehicle() { }
    public void OnExitVehicle() { }
    public void StartBlinking(BlinkType type, float duration = 1F / 0F) { }
    public void StopBlinking(BlinkType type) { }
    public void VisualizeBulletImpact(VoxelHit voxelHit, Ray lineOfFire, int shooterActorNumber, float damage = 100f) { }
    public bool HasModifierEffect(AvatarModifierEffect modifierEffect) { return default; }
}
