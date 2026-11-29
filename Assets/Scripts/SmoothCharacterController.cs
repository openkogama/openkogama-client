using System;
using UnityEngine;

public class SmoothCharacterController : MonoBehaviour
{
    private MvCharacterController controller;
    private SmoothPhysicsMovement smoothPhysicsMovement;

    public MvCharacterController Controller { get => default; }

    public SmoothCharacterController() { }

    public void Init(GameObject worldObjectRoot, CullingSubscriberBase cullingSubscriberBase, MVWorldObjectClient worldObjectOwner) { }
    public void Reset() { }
    public void SmoothMove() { }
    private void OnDestroy() { }
    public SmoothCharacterController Clone(GameObject targetGameObject, GameObject seat, CullingSubscriberBase cullingSubscriberBase, MVWorldObjectClient worldObjectOwner) { return default; }
}
