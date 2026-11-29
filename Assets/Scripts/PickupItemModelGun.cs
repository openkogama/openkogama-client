using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

public class PickupItemModelGun : PickupItemWithDelay
{
    public float minDistanceToCubeFire;
    public int maxAmmo;
    public RailRay railGunRayPrefab;
    public float speed;
    public float range;
    public Transform chargeObject;
    public float fireIntervalSecondary;
    public Bullet rocketPrefab;
    public GUICellCursor primaryCursor;
    public GUICellCursor secondaryCursor;
    public AudioClip cubeLandedSound;
    public AudioClip chargeSound;
    public AudioClip releaseSound;
    public AudioClip cubeDestroyedSound;
    public AudioClip firePrimary;
    private float prevFireTime;
    private byte material;
    private bool waitingToFire;
    private int currentAmmo;
    private bool fireMain;
    private bool fireSecondary;
    public CubeBullet cubeBullet;

    public override AvatarItemType Type { get => default; }
    public override int Quantity { get => default; }
    public override int MaxAmmo { get => default; }
    protected override bool IsAmmoDepleted { get => default; }

    public PickupItemModelGun() { }

    private void Update() { }
    private bool DoLineOfFireCheck(out VoxelHit hit) { hit = default; return default; }
    private bool CanInsertCubeAtCubePos(IntVector cubePos) { return default; }
    private void HandleCursors() { }
    public override void OnUnequip() { }
    public override void OnStateChanged(Dictionary<object, object> newState) { }
    public override void ResetAmmo() { }
    protected override void OnFire(bool isLocal) { }
    protected void OnFireSecondary(bool isLocal) { }
    public override void TriggerBegin(int instigatorActorNr) { }
    private bool ShowCursors() { return default; }
    private IEnumerator DoAutoFire() { return default; }
    private bool GetCubePosFromFineGrainedTerrain(VoxelHit voxelHit, float maxDistanceToEdge, ref IntVector pos) { return default; }
    private static int GetEdgeVertexMatchCount(MVWorldObjectClient wo, VoxelHit voxelHit, Face face, Edge edge, Vector3[] edgeVerticesCubeHit) { return default; }
    private void HandleCubeHitLocal(VoxelHit voxelHit, Ray lineOfFire) { }
    private void HandleCubeHit(VoxelHit voxelHit, Ray lineOfFire) { }
    private IntVector GetCubePos(VoxelHit voxelHit) { return default; }
}
