using System;
using System.Collections.Generic;
using UnityEngine;

public class MVBuildModeAvatarRemote : MVBuildModeAvatar, ISpawnRoleRemote
{
    private LaserPointer laserPointer;
    private readonly AvatarRemoteBuildMode avatarRemoteBuildMode;
    private readonly DynamicCullingHandler cullingHandler;

    int ISpawnRoleRemote.Id { get => default; }

    public MVBuildModeAvatarRemote(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(GameObject), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    private void InitializeLaserPointerAndEditCube() { }
    private void ReceivedPlanetPermissionsDataCallback(Dictionary<int, List<int>> planetPermissionsEntries) { }
    private void HandleLaserActive(bool isLocal, bool isActive) { }
    public override void Destroy() { }
    public void Activate(int idFrom, Vector3 position, Quaternion rotation) { }
    public void DeActivate(int idTo) { }
    private void SetLaserPointerVisibility(bool isVisible) { }
    protected override Vector3 GetLookDirection() { return default; }
}
