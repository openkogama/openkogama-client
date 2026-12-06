using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class LobbyStateCamera : MVCameraBase
{
    [SerializeField]
    private Vector3 offset;
    [SerializeField]
    private float height = 1f;
    private Vector3 avatarHeadOffset = new Vector3(0f, 1.5f, 0f);
    private MVAvatarLocal avatarLocal;
    private HashSet<int> ignoreAvatarId;
    protected AvatarCameraDistTransparency avatarCameraDistTransparency;

    public override CameraType CameraType => CameraType.LobbyState;

    public LobbyStateCamera() { }

    public void Initialize(MVAvatarLocal avatarLocal)
    {
        this.avatarLocal = avatarLocal;
        avatarCameraDistTransparency = new AvatarCameraDistTransparency(avatarHeadOffset, 4f, 1f);
    }

    public override void Enter(MVCameraController camController)
    {
        ignoreAvatarId = new HashSet<int> { avatarLocal.Id };
        avatarCameraDistTransparency.Update(avatarLocal);
        MVGameControllerBase.MainCameraManager.StartTransitionCam(0.5f);
    }

    public void SetRotation(Quaternion rotation)
    {
        transform.rotation = rotation;
    }

    public override void UpdateCamera(MVCameraController camController, ProtectedTransform targetTransform)
    {
        Vector3 lookAtPosition = GetLookAtPosition();
        transform.position = lookAtPosition + transform.rotation * offset;
        if (!MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Hidden))
        {
            transform.position = PositionAfterCollision(transform.position, lookAtPosition);
        }
        base.UpdateCamera(camController, targetTransform);
        avatarCameraDistTransparency.Update(avatarLocal);
    }

    private Vector3 PositionAfterCollision(Vector3 desiredPosition, Vector3 moveToPosition) { return default; }

    private Vector3 GetLookAtPosition()
    {
        return avatarLocal.Transform.position + new Vector3(0f, height, 0f);
    }

    public override void Exit(MVCameraController camController)
    {
        MVGameControllerBase.MainCameraManager.StartTransitionCam(0.5f);
    }

    public override void Reset()
    {
        transform.rotation = Quaternion.identity;
    }
}
