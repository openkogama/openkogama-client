using System;
using MV.WorldObject;
using UnityEngine;

public class CellCursorCubeMesh
{
    private IntVector pos;
    private float fadeOutTime;
    private float prevCursorSetTime;
    private GameObject gameObject;

    public float PrevCursorSetTime { get => default; }
    public IntVector LocalPos { get => default; }
    public GameObject GameObject { get => default; }

    public CellCursorCubeMesh() { }

    public void SetCursorCube(IntVector position, GameObject cubeGameObject) { }
    public void Update() { }
    public void Destroy() { }
}
