using System;
using UnityEngine;

public class StreamedTextureToSharedMaterial : StreamingAsset<Texture2D, Texture2D>
{
    [Header("Configuration")]
    [SerializeField]
    [Tooltip("For standard unity shaders \"_MainTex\" is the main textures name.")]
    protected string shaderTextureVariableName;
    [Header("Dependencies")]
    [SerializeField]
    protected Material material;

    public StreamedTextureToSharedMaterial() { }

    public void Reset() { }
    protected override void OnAssetSet() { }
}
