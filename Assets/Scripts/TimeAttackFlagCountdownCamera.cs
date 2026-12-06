using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class TimeAttackFlagCountdownCamera : MVCameraBase
{
    [SerializeField]
    private Vector3 offset;
    private HashSet<int> ignoreAvatarId;
    private MVAvatarLocal avatarLocal;

    public override CameraType CameraType => CameraType.TimeAttackFlagCountdownCamera;

    public TimeAttackFlagCountdownCamera() { }

    public void Initialize(MVAvatarLocal avatarLocal)
    {
        this.avatarLocal = avatarLocal;
    }

    public override void Enter(MVCameraController camController)
    {
        ignoreAvatarId = new HashSet<int> { avatarLocal.Id };
        MVGameControllerBase.MainCameraManager.StartTransitionCam(0.5f);
        base.Enter(camController);
    }

    public override void Exit(MVCameraController camController)
    {
        MVGameControllerBase.MainCameraManager.StartTransitionCam(0.5f);
    }

    public override void Reset()
    {
        transform.rotation = Quaternion.identity;
    }

    public override void UpdateCamera(MVCameraController camController, ProtectedTransform targetTransform)
    {
        base.UpdateCamera(camController, targetTransform);
        Vector3 position = avatarLocal.Position;
        transform.position = position + transform.rotation * offset;
        if (!avatarLocal.IsInMode(SpawnRoleModeType.Hidden))
        {
            transform.position = PositionAfterCollision(transform.position, position);
        }
    }

    private Vector3 PositionAfterCollision(Vector3 desiredPosition, Vector3 moveToPosition) { return default; }
}
