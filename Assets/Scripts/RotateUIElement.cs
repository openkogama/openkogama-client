using System;
using UnityEngine;

public class RotateUIElement : MonoBehaviour
{
    public float rotationSpeed = 360f;
    [SerializeField]
    private bool repeatRotationFromAngle;
    [SerializeField]
    private float resetRotationAtAngle;
    [SerializeField]
    private float repeatRotationTimeOffset;
    private Quaternion originalRotation;
    private float resettingTimestamp;
    private float lastRotationUpdate;

    public RotateUIElement() { }

    private void Awake() { }

    private void Update()
    {
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime, Space.World);
    }
}
