using System;
using UnityEngine;

public class CollectTheItemLineObject : ObjectPrefab
{
    public LineRenderer lineRenderer;

    public CollectTheItemLineObject() { }

    protected override void OnValidate()
    {
        lineRenderer = GetComponentInChildren<LineRenderer>();
    }
}
