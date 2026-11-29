using System;
using UnityEngine;

public class CubeBullet : MonoBehaviour
{
    [SerializeField]
    private MeshFilter meshFilter;
    [SerializeField]
    private MeshRenderer meshRenderer;

    public byte MaterialID { get; private set; }
    public MeshFilter MeshFilter { get => default; }
    public MeshRenderer MeshRenderer { get => default; }

    public CubeBullet() { }

    private void Update() { }
    public void SetCubeMaterial(byte id) { }
}
