using System;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(WaterBase))]
public class SpecularLighting : MonoBehaviour
{
    public Transform specularLight;
    private WaterBase waterBase;

    public SpecularLighting() { }

    public void Start() { }
    public void Update() { }
}
