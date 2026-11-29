using System;
using UnityEngine;

public class MVCountingCubeDigit : MonoBehaviour
{
    public Material CountingCubeDigitMaterial;
    private MeshRenderer meshRenderer;
    private int _number;

    public int Number { get => default; set { } }
    public MeshRenderer MeshRenderer { get => default; }

    public MVCountingCubeDigit() { }

    private void Awake() { }
    private void SetMaterialOffset() { }
}
