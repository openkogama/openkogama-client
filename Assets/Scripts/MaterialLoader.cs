using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;

public class MaterialLoader : MonoBehaviour
{
    private const string NoisePath = "AssetBundles/Textures/noisetexture.unity3d";
    private const string AtlasPath = "AssetBundles/Atlas/";
    private const string HighResAtlasFileName = "atlashigh";
    private const string MidResAtlasFileName = "atlasmid";
    private const string LowResAtlasFileName = "atlaslow";
    private const string SM3FileEnding = "array.unity3d";
    private const string SM2FileEnding = ".unity3d";
    [SerializeField]
    private Material cubeModelMaterialSM3;
    [SerializeField]
    private Material cubeModelMaterialSM3Transp;
    [SerializeField]
    private Material cubeModelMaterialSM2;
    [SerializeField]
    private Material cubeModelMaterialSM2Transp;
    [SerializeField]
    private Material cubeModelMaterialMobile;
    [SerializeField]
    private Material cubeModelMaterialMobileTransp;
    [SerializeField]
    private Shader pickupUnavailableShaderArray;
    [SerializeField]
    private Shader pickupUnavailableShader;
    [SerializeField]
    private Shader wireframeShader;
    [SerializeField]
    private Shader defaultDiffuseShader;
    [SerializeField]
    private Texture2DArray veryLowTextureArray;
    [SerializeField]
    private Texture2D veryLowTexture;
    private uint atlasHash;
    private bool isUsingSM3Shader;
    private bool isUsingMobileShader;
    private bool isStreamingTexture;
    private int storedTextureQuality;
    private TextureQualityLevel selectedQuality;
    private Texture2DArray highTexture2DArray;
    private Texture2DArray midTexture2DArray;
    private Texture2DArray lowTexture2DArray;
    private Texture2D highTexture2D;
    private Texture2D midTexture2D;
    private Texture2D lowTexture2D;

    public Material CubeModelMaterial { get; private set; }
    public Material CubeModelMaterialTransp { get; private set; }
    public Shader WireframeShader => wireframeShader;
    public Shader DefaultDiffuseShader => defaultDiffuseShader;
    public Shader StandardItemUnavailableShader { get => default; }

    public MaterialLoader() { }

    protected void Awake() { }
    protected void OnDestroy() { }

    public bool CheckAtlasIntegrity()
    {
        bool flag = Hash((Texture2D)CubeModelMaterial.mainTexture) == atlasHash;
        if (!flag)
        {
            StatHatWrapper.Count("TextureAtlasHackDetected", 1);
        }
        return flag;
    }

    public Shader GetCubeModelUnavailableShader()
    {
        if (isUsingSM3Shader)
        {
            return pickupUnavailableShaderArray;
        }
        return pickupUnavailableShader;
    }

    private void SetMainTexture(Texture texture, bool isGameModeInitialized = true) { }
    private bool CalculateIfUsingSM3Shader() { return default; }

    private bool CalculateIsUsingMobileShader()
    {
        return isUsingSM3Shader && MVGameControllerBase.WebPlayAsTouch;
    }

    private Material PickMaterial(bool opaque) { return default; }
    public void SetTextureQuality(TextureQualityLevel quality) { }
    private IEnumerator DownloadNoiseAfterInit() { return default; }
    private void DownloadNoiseWhenPossible() { }
    private void NoiseCallback(UnityWebRequest www) { }
    private void DownloadAtlasWhenPossible() { }
    private void AtlasCallback(UnityWebRequest www) { }
    private Texture StoreAtlasTexture(AssetBundle assetBundle, string assetName) { return default; }
    private uint Hash(Texture tex) { return default; }
    public string MaterialLoaderInfo() { return default; }
}
