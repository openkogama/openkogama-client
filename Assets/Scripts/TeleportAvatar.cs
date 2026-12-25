using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using Object = UnityEngine.Object;

public class TeleportAvatar : MonoBehaviour
{
    public float teleportTime = 2f;
    public Vector3 targetPosition;
    public Vector3 originPosition;
    public MVAvatarLocal avatar;
    private bool shouldCancelTeleportation;

    public int TeleporterOrigin { get; set; } = -1;
    public int TeleporterDestination { get; set; } = -1;

    private delegate void ActionDelegate(float time);

    public TeleportAvatar() { }

    private IEnumerator DoForSeconds(float duration, ActionDelegate body)
    {
        float t = 0f;
        while (t < duration)
        {
            body(t / duration);
            t += Time.deltaTime;
            yield return 0;
        }
        body(1f);
    }

    private float BlockStep(float t, float steps)
    {
        return Mathf.Round(t * steps) / steps;
    }

    private IEnumerator Start()
    {
        if (TeleporterOrigin < 0 || TeleporterDestination < 0)
        {
            Debug.LogError("No teleporter defined for teleportation");
            yield break;
        }
        MVGameControllerBase.OperationRequests.TriggerBoxEnter(TeleporterOrigin, avatar.Id);
        avatar.WorldPosition = originPosition;
        if (avatar.PickupOwner.CurrentItem != null)
        {
            avatar.PickupOwner.CurrentItem.AbleToFire = false;
        }
        MVRigidBody rigidBody = avatar.GameObject.GetComponent<MVRigidBody>();
        if (rigidBody != null)
        {
            rigidBody.IsMovementLocked = true;
            rigidBody.Reset();
        }
        MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.OnChange += OnAvatarStateChanged;
        yield return StartCoroutine(DoForSeconds(teleportTime, (float t) =>
        {
            avatar.SetTransparency = 1f - BlockStep(t, 10f);
        }));
        if (shouldCancelTeleportation)
        {
            avatar.SetTransparency = 1f;
        }
        else
        {
            avatar.WorldPosition = targetPosition;
            avatar.SyncPos = targetPosition;
            transform.position = targetPosition;
            rigidBody.Reset();
            yield return StartCoroutine(DoForSeconds(teleportTime, (float t) =>
            {
                avatar.SetTransparency = BlockStep(t, 10f);
            }));
        }
        EndTeleportation(rigidBody);
    }

    private void CancelTeleportation()
    {
        shouldCancelTeleportation = true;
    }

    private void OnAvatarStateChanged(SpawnRoleModeType mode)
    {
        CancelTeleportation();
    }

    private void EndTeleportation(MVRigidBody rigidBody)
    {
        if (rigidBody != null)
        {
            rigidBody.IsMovementLocked = false;
        }
        if (avatar.PickupOwner.CurrentItem != null)
        {
            avatar.PickupOwner.CurrentItem.AbleToFire = true;
        }
        MVGameControllerBase.OperationRequests.TriggerBoxExit(TeleporterOrigin, avatar.Id);
        MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.OnChange -= OnAvatarStateChanged;
        Object.Destroy(gameObject);
    }
}
