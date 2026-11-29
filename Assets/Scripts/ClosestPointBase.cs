using System;
using UnityEngine;

public abstract class ClosestPointBase : MonoBehaviour
{
    protected ClosestPointBase() { }

    public abstract Vector3 GetClosestPoint(Vector3 from);
}
