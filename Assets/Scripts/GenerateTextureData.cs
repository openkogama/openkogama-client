using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateTextureData : MonoBehaviour
{
    public static bool IsCreatingScreenShot { get; private set; }

    public GenerateTextureData() { }

    public void GenerateTextureDataCameraView(Action<byte[]> callback) { }
    private IEnumerator GenerateTexture(Action<byte[]> textureDataCallback) { return default; }
    public static void AddPostProcessing(GameObject screenshotCamObject, MainCameraManager mainCameraManager, LayerFlags layers) { }
}
