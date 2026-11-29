using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class TeleportAvatar : MonoBehaviour
{
    public float teleportTime;
    public Vector3 targetPosition;
    public Vector3 originPosition;
    public MVAvatarLocal avatar;
    private bool shouldCancelTeleportation;

    public int TeleporterOrigin { get; set; }
    public int TeleporterDestination { get; set; }

    private delegate void ActionDelegate(float time);

    public TeleportAvatar() { }

    private IEnumerator DoForSeconds(float duration, ActionDelegate body) { return default; }
    private float BlockStep(float t, float steps) { return default; }
    private IEnumerator Start() { return default; }
    private void CancelTeleportation() { }
    private void OnAvatarStateChanged(SpawnRoleModeType mode) { }
    private void EndTeleportation(MVRigidBody rigidBody) { }
}
