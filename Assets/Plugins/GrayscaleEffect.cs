using System;
using UnityEngine;

[AddComponentMenu("Image Effects/Grayscale")]
[ExecuteInEditMode]
public class GrayscaleEffect : ImageEffectBase
{
    public Texture textureRamp;
    public float rampOffset;

    public GrayscaleEffect() { }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        material.SetTexture("_RampTex", textureRamp);
        material.SetFloat("_RampOffset", rampOffset);
        Graphics.Blit(source, destination, material);
    }
}
