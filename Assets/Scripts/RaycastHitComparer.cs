using System;
using System.Collections.Generic;
using UnityEngine;

public class RaycastHitComparer : Comparer<UnityEngine.RaycastHit>
{
    public RaycastHitComparer() { }

    public override int Compare(UnityEngine.RaycastHit a, UnityEngine.RaycastHit b)
    {
        return a.distance.CompareTo(b.distance);
    }
}
