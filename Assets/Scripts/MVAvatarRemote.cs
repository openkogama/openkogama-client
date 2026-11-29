using System;
using System.Collections.Generic;
using UnityEngine;

public class MVAvatarRemote : MVAvatar, IBulletImpactVisualizer, ISpawnRoleRemote
{
    private readonly DynamicCullingHandler cullingHandler;
    private CapsuleCollider triggerCollider;
    private AvatarRemoteMovementCalculator avatarRemoteMovementCalculator;
    private const float ImpulseMagnitudeFactor = 0.6f;
    private const float VelocityMinMagnitude = 1500f;
    private const float VelocityMaxMagnitude = 5000f;
    private const float MinVelocity = 700f;
    private const float HitTimeOut = 2f;
    private float prevHitTime;

    public bool IsInVehicle { get; private set; }
    public override Vector3 VelocityRelative { get => default; }
    public override Vector3 VelocityAbsolute { get => default; }
    int ISpawnRoleRemote.Id { get => default; }

    public MVAvatarRemote(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(GameObject), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void OnResume() { }
    private void OnObserve() { }
    private void InitAvatarState() { }
    public override void Destroy() { }
    private void InitializeHealth() { }
    private void InitializeShield() { }
    private CapsuleCollider CreateTriggerCollider() { return default; }
    protected override void OnAnimationChange(object newAnimationData) { }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    protected override void AvatarStateChangedHandler(object a) { }
    private void ShowBody() { }
    private void HideBody() { }
    protected override void AttachBody(MVBody newBody) { }
    public override void OnEnterVehicle() { }
    public override void OnLeaveVehicle() { }
    public void VisualizeBulletImpact(VoxelHit voxelHit, Ray lineOfFire, int shooterActorNumber, float damage = 100f) { }
    public void Activate(int idFrom, Vector3 position, Quaternion rotation) { }
    public void DeActivate(int idTo) { }
}
