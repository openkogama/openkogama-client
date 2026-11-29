using System;
using MV.WorldObject;
using UnityEngine;

public class ObjectLinkObjectScript : LinkObjectBase
{
    [SerializeField]
    private BoxCollider boxCollider;
    [SerializeField]
    private LineRenderer lineRenderer;

    public ObjectLinkObjectScript() { }

    private void Awake() { }
    public void Initialize(ObjectLink link) { }
    private bool UpdatePositions(ObjectLink link) { return default; }
    public void UpdateLinkVisual(ObjectLink link) { }
}
