using System;
using UnityEngine;

public class ClosestPointPoint : ClosestPointBase
{
    [SerializeField]
    private Transform transform;

    public ClosestPointPoint() { }

    public void Init(Transform t)
    {
        transform = t;
    }

    public override Vector3 GetClosestPoint(Vector3 from)
    {
        return GetClosestPoint();
    }

    public Vector3 GetClosestPoint()
    {
        return transform.position;
    }

    private void OnValidate()
    {
        if (transform == null)
        {
            transform = GetComponent<Transform>();
        }
    }
}
