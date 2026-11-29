using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReviveScreenshotGenerator : MonoBehaviour
{
    public ReviveScreenshotGenerator() { }

    public void GenerateTextureDataCameraViewAtTransform(Action<byte[]> callback, Vector3 cameraPos, Quaternion cameraRot, int width, int height) { }
    private IEnumerator GenerateTexture(Action<byte[]> textureDataCallback, Vector3 cameraPos, Quaternion cameraRot, int width, int height) { return default; }
}
