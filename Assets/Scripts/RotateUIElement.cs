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
    private float repeatRotationTimeOffset = 0.4f;
    private Quaternion originalRotation;
    private float resettingTimestamp;
    private float lastRotationUpdate = -100f;

    public RotateUIElement() { }

    private void Awake()
    {
        originalRotation = transform.rotation;
    }

    private void Update()
    {
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime, Space.World);
    }
}
