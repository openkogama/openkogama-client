using System;
using UnityEngine;

public class AvatarRemoteMovementCalculator : MonoBehaviour
{
    private Vector3 prevPos;
    private Vector3 velocityEstimate;

    public Vector3 VelocityEstimate { get => default; }

    public AvatarRemoteMovementCalculator() { }

    private void Awake() { }
    private void Update() { }
}
