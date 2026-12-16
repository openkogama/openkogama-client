using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateTextureData : MonoBehaviour
{
    public static bool IsCreatingScreenShot { get; private set; }

    public GenerateTextureData() { }

    public void GenerateTextureDataCameraView(Action<byte[]> callback)
    {
        if (IsCreatingScreenShot)
        {
            UnityEngine.Object.Destroy(gameObject);
            Debug.LogError("Texture is being generated");
        }
        else
        {
            StartCoroutine(GenerateTexture(callback));
        }
    }

    private IEnumerator GenerateTexture(Action<byte[]> textureDataCallback)
    {
        IsCreatingScreenShot = true;
        GameObject screenshotCamObject = new GameObject
        {
            layer = LayerMask.NameToLayer("Default")
        };
        SkyboxManager skyboxManager = MVGameControllerBase.SkyboxManager;
        Color color = ((!(skyboxManager != null)) ? SkyboxManager.defaultColor : skyboxManager.currentColor);
        Camera screenshotCam = screenshotCamObject.AddComponent<Camera>();
        MainCameraManager mainCameraManager = MVGameControllerBase.MainCameraManager;
        Camera main = Camera.main;
        float aspect = main.aspect;
        screenshotCam.clearFlags = main.clearFlags;
        screenshotCam.backgroundColor = color;
        Skybox skybox = screenshotCamObject.AddComponent<Skybox>();
        screenshotCamObject.AddComponent<FlareLayer>();
        skybox.material = mainCameraManager.Skybox.material;
        screenshotCam.fieldOfView = main.fieldOfView;
        screenshotCam.aspect = aspect;
        screenshotCam.nearClipPlane = main.nearClipPlane;
        LayerFlags layers = LayerFlags.Default | LayerFlags.Water | LayerFlags.Player;
        screenshotCam.cullingMask = LayerUtil.GetMask(layers);
        GameObject gameObject2 = main.gameObject;
        screenshotCamObject.transform.position = gameObject2.transform.position;
        screenshotCamObject.transform.rotation = gameObject2.transform.rotation;
        AddPostProcessing(screenshotCamObject, mainCameraManager, layers);
        int height = (int)(920f / aspect);
        RenderTexture screenshotRenderTexture = new RenderTexture(920, height, 24)
        {
            antiAliasing = 8,
            anisoLevel = 16
        };
        screenshotCam.targetTexture = screenshotRenderTexture;
        yield return 0;
        yield return 0;
        RenderTexture.active = screenshotRenderTexture;
        Texture2D screenshotTexture = new Texture2D(920, height, TextureFormat.RGB24, mipChain: false);
        screenshotTexture.ReadPixels(new Rect(0f, 0f, 920f, height), 0, 0);
        screenshotTexture.Apply();
        byte[] bytes = screenshotTexture.EncodeToPNG();
        textureDataCallback((byte[])bytes.Clone());
        screenshotCam.targetTexture = null;
        screenshotRenderTexture.Release();
        RenderTexture.active = null;
        UnityEngine.Object.Destroy(screenshotCamObject);
        UnityEngine.Object.Destroy(gameObject);
        IsCreatingScreenShot = false;
    }

    public static void AddPostProcessing(GameObject screenshotCamObject, MainCameraManager mainCameraManager, LayerFlags layers)
    {
        if (PostProcessingManager.HasGamePostProcessEffects)
        {
            screenshotCamObject.AddComponent<PostProcessingManager>().Initialize(PostProcessingManager.CurrentPostProcessingSettings);
        }
    }
}
