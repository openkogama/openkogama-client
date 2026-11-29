using System;
using UnityEngine;

public abstract class MaterialAnimator : MonoBehaviour
{
    public Material targetMaterial;

    public Material TargetMaterial { get => default; set { } }

    protected MaterialAnimator() { }
}
