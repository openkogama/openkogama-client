using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets.Scripts.ProfileSettings;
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
    public Shader StandardItemUnavailableShader => pickupUnavailableShader;

    public MaterialLoader() { }

    protected void Awake()
    {
        isStreamingTexture = false;
        storedTextureQuality = -1;
        selectedQuality = TextureQualityLevel.VeryLow;
        TextureAtlasData.Initialize();
        isUsingSM3Shader = CalculateIfUsingSM3Shader();
        isUsingMobileShader = CalculateIsUsingMobileShader();
        CubeModelMaterial = UnityEngine.Object.Instantiate(PickMaterial(true));
        CubeModelMaterialTransp = UnityEngine.Object.Instantiate(PickMaterial(false));
        SetMainTexture(isUsingSM3Shader ? (Texture)veryLowTextureArray : veryLowTexture, false);
        TextureAtlasData.StreamAtlasDataToMaterial(CubeModelMaterial, isUsingSM3Shader);
        TextureAtlasData.StreamAtlasDataToMaterial(CubeModelMaterialTransp, isUsingSM3Shader);
        StartCoroutine(DownloadNoiseAfterInit());
    }

    protected void OnDestroy()
    {
        UnityEngine.Object.Destroy(CubeModelMaterial);
        UnityEngine.Object.Destroy(CubeModelMaterialTransp);
        AsyncWWWManager.UnsubscribeWWWRequest(AtlasCallback);
    }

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

    private void SetMainTexture(Texture texture, bool isGameModeInitialized = true)
    {
        atlasHash = Hash(texture);
        texture.filterMode = ProfileSettingsManager.TextureFilter;
        texture.anisoLevel = ProfileSettingsManager.AnisoLevelToInt(ProfileSettingsManager.AnistropicFilteringLevel);
        CubeModelMaterial.SetTexture("_MainTex", texture);
        CubeModelMaterialTransp.SetTexture("_MainTex", texture);
        if (!isUsingSM3Shader)
        {
            TextureAtlasData.StreamAtlasUVsToMaterial(CubeModelMaterial);
            TextureAtlasData.StreamAtlasUVsToMaterial(CubeModelMaterialTransp);
            RefreshMaterialCopies(texture);
        }
        if (isGameModeInitialized && MVGameControllerBase.GameSessionData.gameMode != MVGameMode.Play && MVGameControllerBase.GameSessionData.gameMode != MVGameMode.SpacePlay)
        {
            MVGameControllerBase.Game.MaterialRepository.GenerateMaterialButtonTextures();
        }
    }

    private void RefreshMaterialCopies(Texture texture)
    {
        foreach (Material material in Resources.FindObjectsOfTypeAll<Material>())
        {
            if (material.shader == CubeModelMaterial.shader || material.shader == CubeModelMaterialTransp.shader)
            {
                material.SetTexture("_MainTex", texture);
                TextureAtlasData.StreamAtlasUVsToMaterial(material);
            }
        }
    }

    private bool CalculateIfUsingSM3Shader()
    {
        bool flag = SystemInfo.graphicsShaderLevel >= 35 && (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3);
        return flag && Application.platform != RuntimePlatform.WebGLPlayer;
    }

    private bool CalculateIsUsingMobileShader()
    {
        return isUsingSM3Shader && MVGameControllerBase.WebPlayAsTouch;
    }

    private Material PickMaterial(bool opaque)
    {
        if (isUsingSM3Shader && !isUsingMobileShader)
        {
            return opaque ? cubeModelMaterialSM3 : cubeModelMaterialSM3Transp;
        }
        if (isUsingSM3Shader && isUsingMobileShader)
        {
            return opaque ? cubeModelMaterialMobile : cubeModelMaterialMobileTransp;
        }
        if (!isUsingSM3Shader)
        {
            return opaque ? cubeModelMaterialSM2 : cubeModelMaterialSM2Transp;
        }
        throw new NullReferenceException("No Material chosen");
    }

    public void SetTextureQuality(TextureQualityLevel quality)
    {
        if (quality == selectedQuality)
        {
            return;
        }
        if (isStreamingTexture)
        {
            storedTextureQuality = (int)quality;
            return;
        }
        selectedQuality = quality;
        Texture texture;
        switch (quality)
        {
        case TextureQualityLevel.Low:
            texture = isUsingSM3Shader ? (Texture)lowTexture2DArray : lowTexture2D;
            break;
        case TextureQualityLevel.Medium:
            texture = isUsingSM3Shader ? (Texture)midTexture2DArray : midTexture2D;
            break;
        case TextureQualityLevel.High:
            texture = isUsingSM3Shader ? (Texture)highTexture2DArray : highTexture2D;
            break;
        default:
            texture = isUsingSM3Shader ? (Texture)veryLowTextureArray : veryLowTexture;
            break;
        }
        if (texture != null)
        {
            SetMainTexture(texture);
        }
        else
        {
            DownloadAtlasWhenPossible();
        }
    }

    private IEnumerator DownloadNoiseAfterInit()
    {
        yield return new WaitForSeconds(3f);
        DownloadNoiseWhenPossible();
    }

    private void DownloadNoiseWhenPossible()
    {
        if (!Urls.StreamingAssetUrlReady())
        {
            Urls.onStreamingAssetsUrlAvailable = (Urls.OnStreamingAssetsUrlAvailable)Delegate.Combine(Urls.onStreamingAssetsUrlAvailable, new Urls.OnStreamingAssetsUrlAvailable(DownloadNoiseWhenPossible));
            return;
        }
        Urls.onStreamingAssetsUrlAvailable = (Urls.OnStreamingAssetsUrlAvailable)Delegate.Remove(Urls.onStreamingAssetsUrlAvailable, new Urls.OnStreamingAssetsUrlAvailable(DownloadNoiseWhenPossible));
        AsyncWWWManager.WWWRequest(new CachedAssetBundleRequest(Urls.StreamingAssets + "AssetBundles/Textures/noisetexture.unity3d", NoiseCallback, WWWRequestPriority.WaitUntilSyncronizingIsDone));
    }

    private void NoiseCallback(UnityWebRequest www)
    {
        AssetBundle content = DownloadHandlerAssetBundle.GetContent(www);
        string[] allAssetNames = content.GetAllAssetNames();
        if (allAssetNames.Length == 0)
        {
            Debug.LogError("Failed to load noise texture from bundle");
            return;
        }
        Texture2D texture2D = content.LoadAsset<Texture2D>(allAssetNames[0]);
        content.Unload(false);
        texture2D.filterMode = FilterMode.Trilinear;
        CubeModelMaterial.SetTexture("_Noise", texture2D);
        CubeModelMaterialTransp.SetTexture("_Noise", texture2D);
    }

    private void DownloadAtlasWhenPossible()
    {
        isStreamingTexture = true;
        if (!Urls.StreamingAssetUrlReady())
        {
            Urls.onStreamingAssetsUrlAvailable = (Urls.OnStreamingAssetsUrlAvailable)Delegate.Combine(Urls.onStreamingAssetsUrlAvailable, new Urls.OnStreamingAssetsUrlAvailable(DownloadAtlasWhenPossible));
            return;
        }
        Urls.onStreamingAssetsUrlAvailable = (Urls.OnStreamingAssetsUrlAvailable)Delegate.Remove(Urls.onStreamingAssetsUrlAvailable, new Urls.OnStreamingAssetsUrlAvailable(DownloadAtlasWhenPossible));
        string text = LowResAtlasFileName;
        switch (selectedQuality)
        {
        case TextureQualityLevel.Medium:
            text = MidResAtlasFileName;
            break;
        case TextureQualityLevel.High:
            text = HighResAtlasFileName;
            break;
        }
        AsyncWWWManager.WWWRequest(new CachedAssetBundleRequest(Urls.StreamingAssets + "AssetBundles/Atlas/" + text + (isUsingSM3Shader ? SM3FileEnding : SM2FileEnding), AtlasCallback, WWWRequestPriority.WaitUntilSyncronizingIsDone));
    }

    private void AtlasCallback(UnityWebRequest www)
    {
        isStreamingTexture = false;
        AssetBundle content = DownloadHandlerAssetBundle.GetContent(www);
        string[] allAssetNames = content.GetAllAssetNames();
        if (allAssetNames.Length == 0)
        {
            Debug.LogError("Failed to load atlas texture from bundle");
            return;
        }
        Texture texture = StoreAtlasTexture(content, allAssetNames[0]);
        content.Unload(false);
        if (storedTextureQuality != -1)
        {
            SetTextureQuality((TextureQualityLevel)storedTextureQuality);
            storedTextureQuality = -1;
        }
        else
        {
            SetMainTexture(texture);
        }
    }

    private Texture StoreAtlasTexture(AssetBundle assetBundle, string assetName)
    {
        if (isUsingSM3Shader)
        {
            Texture2DArray texture2DArray = assetBundle.LoadAsset<Texture2DArray>(assetName);
            switch (selectedQuality)
            {
            case TextureQualityLevel.Low:
                lowTexture2DArray = texture2DArray;
                break;
            case TextureQualityLevel.Medium:
                midTexture2DArray = texture2DArray;
                break;
            case TextureQualityLevel.High:
                highTexture2DArray = texture2DArray;
                break;
            }
            return texture2DArray;
        }
        Texture2D texture2D = assetBundle.LoadAsset<Texture2D>(assetName);
        switch (selectedQuality)
        {
        case TextureQualityLevel.Low:
            lowTexture2D = texture2D;
            break;
        case TextureQualityLevel.Medium:
            midTexture2D = texture2D;
            break;
        case TextureQualityLevel.High:
            highTexture2D = texture2D;
            break;
        }
        return texture2D;
    }

    private uint Hash(Texture tex)
    {
        return (uint)tex.GetHashCode();
    }

    public string MaterialLoaderInfo()
    {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append("Is using sm3: ").Append(isUsingSM3Shader);
        stringBuilder.Append(" Is Using Mobile Shader: ").Append(isUsingMobileShader);
        stringBuilder.Append(" Set Texture Quality: ").Append(selectedQuality.ToString());
        return stringBuilder.ToString();
    }
}
