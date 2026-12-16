using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

public class PickupItemHand : PickupItemWithDelay
{
    public float pushMagnitude = 500f;
    public float pushRadius = 3f;

    public override AvatarItemType Type => AvatarItemType.Hand;
    public override bool FirstPerson => false;
    public override bool GunMode => false;
    public override bool CanUnequip => false;
    public override bool CanHolster => false;
    public override int MaxAmmo => 0;
    public override bool HasUnlimitedAmmo => true;
    public override int Quantity => 0;

    public PickupItemHand() { }

    public override bool CanFire()
    {
        return false;
    }

    private void Awake()
    {
        if (MainCameraManager.IsCameraForcedFirstPerson && firstPersonTransform == null)
        {
            GameObject gameObject = new GameObject("FirstPersonTransform");
            gameObject.transform.SetParent(transform);
            gameObject.transform.localPosition = Vector3.zero;
            firstPersonTransform = gameObject.transform;
        }
    }

    protected override void OnFire(bool isLocal)
    {
    }

    private void DoRemoveCubes()
    {
        Ray ray = new Ray(muzzlePoint.position - owner.LookDirection, owner.LookDirection);
        Debug.DrawLine(ray.origin, ray.origin + ray.direction * 2f, Color.red, 10f);
        if (CollisionDetection.MVHit(ray, out var voxelHit, 2f, new HashSet<int>(), 1 << LayerMask.NameToLayer("Default")))
        {
            MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(voxelHit.woId);
            if (worldObjectClient.WorldObjectType == WorldObjectType.CubeModelPrototypeTerrain || worldObjectClient.WorldObjectType == WorldObjectType.CubeModelTerrainFineGrained)
            {
                MVGameControllerBase.Game.World.RuntimeEventManager.SendRemoveOneFineGrainedCube(voxelHit, 20f);
            }
        }
    }
}
