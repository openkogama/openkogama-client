using System;
using UnityEngine;

public class CubeModelChunkPrefab : MonoBehaviour
{
    [SerializeField]
    private MeshFilter meshFilter;
    [SerializeField]
    private MeshRenderer meshRenderer;
    [SerializeField]
    private BoxCollider boxCollider;

    public MeshFilter MeshFilter { get => default; }
    public MeshRenderer MeshRenderer { get => default; }
    public BoxCollider BoxCollider { get => default; }

    public CubeModelChunkPrefab() { }
}
