using System;
using MV.WorldObject;
using UnityEngine;

public class CellCursorCubeLineMesh
{
    private IntVector pos;
    private float fadeOutTime;
    private float baseAlpha;
    private float prevCursorSetTime;
    private GameObject gameObject;
    private static readonly int ColorID;
    private readonly MeshRenderer meshRenderer;

    public float PrevCursorSetTime { get => default; }
    public IntVector LocalPos { get => default; }
    public GameObject GameObject { get => default; }

    public CellCursorCubeLineMesh(float diagonalWidth, Material material, float fadeOutTime, Vector3[] cubeCorners) { }
    static CellCursorCubeLineMesh() { }

    public void SetCursorCube(IntVector position, GameObject cubeGameObject) { }
    public void Update() { }
    public void Destroy() { }
    public void ChangeMaterial(Material material) { }
}
