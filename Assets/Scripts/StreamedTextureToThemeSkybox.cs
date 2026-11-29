using System;
using UnityEngine;

public class StreamedTextureToThemeSkybox : StreamingAsset<Texture, Texture>
{
    [SerializeField]
    private string shaderPropertyName;
    [SerializeField]
    private ThemeSkybox skybox;

    public StreamedTextureToThemeSkybox() { }

    protected override void OnAssetSet() { }
    protected void Reset() { }
}
