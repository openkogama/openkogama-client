using System;
using UnityEngine;

public class ScreenSizeOptimizer : MonoBehaviour
{
    [SerializeField]
    private Camera cam;
    private RenderTexture renderTarget;
    public static Vector2 originalSize;
    public static bool IsInHalfResolution;
    public static Action OnHalfResolution;
    private int minWidthInPixels = 1024;

    public ScreenSizeOptimizer() { }

    private static void DebugLogWeb(string s) { }

    protected void Awake()
    {
        originalSize = new Vector2(Screen.width, Screen.height);
        UpdateOriginalSizeIfNecessary();
        if (OnHalfResolution != null)
        {
            OnHalfResolution();
        }
        HalfResolution();
    }

    protected void OnDestroy()
    {
        OnHalfResolution = null;
        DebugLogWeb("ScreenSizeOptimizer:OnDestroy - x=" + originalSize.x + " y=" + originalSize.y);
        Screen.SetResolution((int)originalSize.x, (int)originalSize.y, FullScreenController.fullscreenSupported);
        RenderTexture.ReleaseTemporary(renderTarget);
        renderTarget = null;
    }

    private void HalfResolution()
    {
        if (Input.touchCount <= 0 && Screen.width >= minWidthInPixels)
        {
            IsInHalfResolution = true;
            int num = Mathf.Max(Screen.width / 2, minWidthInPixels);
            float num2 = (float)Screen.height / (float)Screen.width;
            int num3 = (int)((float)num * num2);
            DebugLogWeb("ScreenSizeOptimizer:HalfResolution - aspect=" + num2 + " newHeight=" + num3);
            SetResolution(num, num3);
        }
    }

    public void SetResolution(int newWidth, int newHeight)
    {
        DebugLogWeb("ScreenSizeOptimizer:SetResolution - w=" + newWidth + " h=" + newHeight);
        if (renderTarget != null)
        {
            RenderTexture.ReleaseTemporary(renderTarget);
        }
        renderTarget = RenderTexture.GetTemporary(newWidth, newHeight, 24, RenderTextureFormat.ARGB32);
        renderTarget.anisoLevel = 1;
        Screen.SetResolution(newWidth, newHeight, FullScreenController.fullscreenSupported);
    }

    public void OnPreRender()
    {
        cam.targetTexture = renderTarget;
    }

    private void OnPostRender()
    {
        cam.targetTexture = null;
        Graphics.Blit(renderTarget, (RenderTexture)null);
    }

    public static void UpdateOriginalSizeIfNecessary()
    {
        DebugLogWeb("ScreenSizeOptimizer:UpdateOriginalSizeIfNecessary - original size: " + originalSize);
    }
}
