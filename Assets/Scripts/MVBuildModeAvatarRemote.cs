using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class MVBuildModeAvatarRemote : MVBuildModeAvatar, ISpawnRoleRemote
{
    private LaserPointer laserPointer;
    private readonly AvatarRemoteBuildMode avatarRemoteBuildMode;
    private DynamicCullingHandler cullingHandler = new DynamicCullingHandler(3.5f);

    int ISpawnRoleRemote.Id => Id;

    public MVBuildModeAvatarRemote(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, PrefabPool.Instance.MVAvatarRemoteBuildModePrefab, worldObjects)
    {
        avatarRemoteBuildMode = gameObject.GetComponent<AvatarRemoteBuildMode>();
        SetNetworkObject(local: false);
    }

    public override void Initialize()
    {
        base.Initialize();
        avatarRemoteBuildMode.Initialize(OwnerActorNr, this);
        limbManager = new AvatarLimbManagerRemote();
        limbManager.Initialize(this, body, avatarRemoteBuildMode.EnabledChangeHandler, limbRotationRuntimeData);
        body.StartAnimation("Idle");
        body.GameObject.SetActive(value: true);
        gameObject.SetActive(value: false);
        MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(OwnerActorNr).NotifyAvatarCreated(Id);
        InitializeLaserPointerAndEditCube();
    }

    private void InitializeLaserPointerAndEditCube()
    {
        if (MVGameControllerBase.GameMode == MVGameMode.CharacterEditor)
        {
            laserPointer = InitLaser(isLocal: false);
            laserPointer.OnLaserActive = (Action<bool, bool>)Delegate.Combine(laserPointer.OnLaserActive, new Action<bool, bool>(HandleLaserActive));
        }
        else if (!PlanetOwnershipsManager.Instance.RecievedPlanetOwnershipData)
        {
            PlanetOwnershipsManager.Instance.OnReceivedPlanetPermissionsData += ReceivedPlanetPermissionsDataCallback;
        }
        else
        {
            ReceivedPlanetPermissionsDataCallback(PlanetOwnershipsManager.Instance.PlanetPermissionsEntries);
        }
    }

    private void ReceivedPlanetPermissionsDataCallback(Dictionary<int, List<int>> planetPermissionsEntries)
    {
        MVPlayer playerUnsafe = MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(OwnerActorNr);
        if (!planetPermissionsEntries.ContainsKey(playerUnsafe.ProfileID))
        {
            Debug.LogError("Remote Avatar " + playerUnsafe.UserProfileData.UserName + " is not included in planet permissions in database");
        }
        else if (planetPermissionsEntries[playerUnsafe.ProfileID].Contains((int)PlanetPermissionType.CanEditWorld))
        {
            laserPointer = InitLaser(isLocal: false);
            laserPointer.OnLaserActive = (Action<bool, bool>)Delegate.Combine(laserPointer.OnLaserActive, new Action<bool, bool>(HandleLaserActive));
        }
    }

    private void HandleLaserActive(bool isLocal, bool isActive)
    {
        if (!isLocal)
        {
            if (isActive)
            {
                cullingHandler.DeActivateCulling();
                gameObject.SetActive(value: true);
            }
            else
            {
                cullingHandler.ActivateCulling(gameObject, new GameObject[1] { body.GameObject });
            }
        }
    }

    public override void Destroy()
    {
        base.Destroy();
        cullingHandler.DeActivateCulling();
        if (PlanetOwnershipsManager.Instance != null)
        {
            PlanetOwnershipsManager.Instance.OnReceivedPlanetPermissionsData -= ReceivedPlanetPermissionsDataCallback;
        }
        if (laserPointer != null)
        {
            laserPointer.OnLaserActive = (Action<bool, bool>)Delegate.Remove(laserPointer.OnLaserActive, new Action<bool, bool>(HandleLaserActive));
        }
    }

    public void Activate(int idFrom, Vector3 position, Quaternion rotation)
    {
        Position = position;
        Rotation = rotation;
        ((MVNetworkListener)MVGameControllerBase.Game.TransformNetworkManager.GetNetworkObject(Id))?.SetToCurrentPosition();
        gameObject.SetActive(value: true);
        SetLaserPointerVisibility(isVisible: true);
        avatarRemoteBuildMode.Activate();
        cullingHandler.ActivateCulling(gameObject, new GameObject[1] { body.GameObject });
    }

    public void DeActivate(int idTo)
    {
        gameObject.SetActive(value: false);
        SetLaserPointerVisibility(isVisible: false);
        avatarRemoteBuildMode.Deactivate();
        cullingHandler.DeActivateCulling();
    }

    private void SetLaserPointerVisibility(bool isVisible)
    {
        if (laserPointer != null)
        {
            laserPointer.gameObject.SetActive(value: false);
        }
    }

    protected override Vector3 GetLookDirection()
    {
        return transform.forward.normalized;
    }
}
