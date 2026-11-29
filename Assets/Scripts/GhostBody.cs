using System;
using UnityEngine;

public class GhostBody : MonoBehaviour
{
    private float angularMaxRotationBase;
    private float angularMaxRotation;
    private float currentAngularRotation;
    private float timeBeforeTargetRotation;

    public GhostBody() { }

    private void Update() { }
    public void SetRotationSpeed(float rotationSpeed) { }
    private void UpdateRotation() { }
    private float RotationWithInertia(float desiredAngularRotation) { return default; }
}
