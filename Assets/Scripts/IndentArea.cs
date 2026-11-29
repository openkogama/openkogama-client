using System;
using UnityEngine;

public class IndentArea : ICursor
{
    private Material materialEdge;
    private Material materialNone;
    private Camera mainCamera;
    private GameObject gameObject;
    private float size;

    public GameObject GameObject { get => default; }
    public float Size { set { } }

    public IndentArea() { }

    public void Remove() { }
    public void UpdateIndentArea(CubePickingInfo info, GameObject cubeGameObject) { }
    public bool IsColliding() { return default; }
    private Vector2[] SetUVs() { return default; }
}
