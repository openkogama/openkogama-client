using System;
using UnityEngine;

[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public class ImageEffectBase : MonoBehaviour
{
    public Shader shader;
    private Material m_Material;

    protected Material material { get => default; }

    public ImageEffectBase() { }

    protected void Start() { }
    protected void OnDisable() { }
}
