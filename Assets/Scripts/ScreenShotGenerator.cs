using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenShotGenerator : MonoBehaviour
{
    public Texture2D genTexture;
    private RenderTexture genRenderTexture;
    private Camera shotCamera;
    private Action<byte[]> generatedScreenShotPNGCallback;
    private Action<Texture2D> generatedScreenShotTexCallback;
    private Vector3 cameraOffset;
    private Vector3 lookAtOffset;
    private bool clonedObject;
    private bool generating;
    private GameObject targetObject;
    private Bounds targetBounds;
    private const int width = 512;
    private const int height = 512;
    private static readonly int renderLayers;

    public ScreenShotGenerator() { }
    static ScreenShotGenerator() { }

    private static ScreenShotGenerator CreateInstance() { return default; }
    public static void Generate(GameObject obj, Vector3 cameraOffset, Vector3 lookAtOffset, Action<byte[]> generatedScreenShotPNGCallback, bool cloneObject = false) { }
    public static void Generate(GameObject obj, Vector3 cameraOffset, Vector3 lookAtOffset, Action<Texture2D> generatedScreenShotTexCallback, bool cloneObject = false) { }
    private void StartGenerate(GameObject obj, Vector3 cameraOffset, Vector3 lookAtOffset, Action<byte[]> generatedScreenShotPNGCallback, bool clonedObject) { }
    private void StartGenerate(GameObject obj, Vector3 cameraOffset, Vector3 lookAtOffset, Action<Texture2D> generatedScreenShotTexCallback, bool clonedObject) { }
    private IEnumerator GenerateCoroutine(GameObject obj) { return default; }
    private void GenerateTexture() { }
    private void InitCamera(int width, int height) { }
    private Vector3 Translate(Vector3 pos, Transform relativeTo, Vector3 translation) { return default; }
    private void OnPreRender() { }
}
