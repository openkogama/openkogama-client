using System;
using MV.WorldObject;
using UnityEngine;

public class LinkObjectScript : LinkObjectBase
{
    [SerializeField]
    private BoxCollider boxCollider;
    [SerializeField]
    private LineRenderer lineRenderer;

    public LinkObjectScript() { }

    private void Awake() { }
    public void Initialize(Link link) { }
    private bool UpdatePositions(Link link) { return default; }
    private Vector3 CalculateUnconnectedLinkPos(Vector3 connectedPos) { return default; }
    public void UpdateLinkVisual(Link link) { }
}
