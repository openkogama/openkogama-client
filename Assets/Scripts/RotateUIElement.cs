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
        if (resettingTimestamp > 0f)
        {
            if (Time.fixedTime - resettingTimestamp <= repeatRotationTimeOffset)
            {
                return;
            }
            transform.rotation = originalRotation;
            resettingTimestamp = -1f;
        }
        if (repeatRotationFromAngle && transform.rotation.eulerAngles.z > resetRotationAtAngle)
        {
            resettingTimestamp = Time.fixedTime;
            return;
        }
        float rotation = Time.deltaTime * rotationSpeed;
        if (Mathf.Abs(rotation - lastRotationUpdate) > 0.0001f)
        {
            lastRotationUpdate = rotation;
            transform.Rotate(Vector3.forward, rotation, Space.World);
        }
    }
}
