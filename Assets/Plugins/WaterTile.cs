using System;
using UnityEngine;

[ExecuteInEditMode]
public class WaterTile : MonoBehaviour
{
    public PlanarReflection reflection;
    public WaterBase waterBase;

    public WaterTile() { }

    public void Start() { }
    private void AcquireComponents() { }
    public void OnWillRenderObject() { }
}
