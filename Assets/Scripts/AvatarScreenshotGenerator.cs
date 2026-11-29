using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarScreenshotGenerator : MonoBehaviour
{
    public Vector3 cameraOffset;
    public Vector3 lookAtOffset;
    public string animationToShoot;
    public float animationTime;
    private ParticleSystem[] particleSystems;
    private BoneAnimation boneAnimation;
    private GameObject bodyCloneGO;
    private Action<Texture2D> screenShotDataTexHandler;

    public AvatarScreenshotGenerator() { }

    public static void Generate(GameObject bodyCloneGO, Action<Texture2D> screenShotDataTexHandler) { }
    public IEnumerator GenerateScreenshot() { return default; }
    private void ScreenShotDataTexHandler(Texture2D screenshotTex) { }
}
