using System;
using Misc;
using UnityEngine;
using UnityEngine.Events;

public static class FullScreenController
{
    private const bool Debugging = false;
    public static bool fullscreenSupported = true;
    private static int screenWidthBeforeFullscreen = 940;
    private static int screenHeightBeforeFullscreen = 482;
    private static bool fullScreen;
    private static bool fullscreenStatCollected;
    private static bool fakeFullscreen;
    private static bool initialized;
    public static UnityAction<bool> OnFullScreenChange;

    public static bool WaitingForFullscreenChange { get; private set; }
    public static bool ShouldHideOrientationWarning => fullScreen && !fakeFullscreen;
    public static bool FullScreen
    {
        get
        {
            return fullScreen;
        }

        set
        {
            if (!initialized || value == fullScreen)
            {
                return;
            }
            bool flag = IsFullscreenSupported();
            if (!flag && !fakeFullscreen)
            {
                return;
            }
            fullScreen = value;
            if (flag)
            {
                HandleSupportedFullscreenStateChange();
            }
            else
            {
                HandleFakeFullscreenStateChange();
            }
        }
    }

    public static void Init(int width, int height, bool init)
    {
        screenWidthBeforeFullscreen = width;
        screenHeightBeforeFullscreen = height;
        initialized = init;
    }

    private static void HandleSupportedFullscreenStateChange()
    {
        WaitingForFullscreenChange = true;
        if (!fullScreen)
        {
            Screen.SetResolution(screenWidthBeforeFullscreen, screenHeightBeforeFullscreen, false);
            return;
        }
        Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
        if (!fullscreenStatCollected)
        {
            StatHatWrapper.Count("FullscreenActivated", 1);
            fullscreenStatCollected = true;
        }
    }

    private static void HandleFakeFullscreenStateChange()
    {
        WaitingForFullscreenChange = true;
        if (!fullScreen)
        {
            ValueTuple<int, int> widthHeight = GetWidthHeight(OrientationControl.CurrentOrientation, screenWidthBeforeFullscreen, screenHeightBeforeFullscreen);
            Screen.SetResolution(widthHeight.Item1, widthHeight.Item2, false);
            BrowserComm.ToJavaScript.ExternalCall("fakeFullScreenOff", Array.Empty<object>());
        }
        else
        {
            ValueTuple<int, int> widthHeight2 = GetWidthHeight(OrientationControl.CurrentOrientation, Screen.currentResolution.width, Screen.currentResolution.height);
            Screen.SetResolution(widthHeight2.Item1, widthHeight2.Item2, false);
            BrowserComm.ToJavaScript.ExternalCall("fakeFullScreenOn", Array.Empty<object>());
        }
    }

    public static void InitSupports(bool fsSupport, bool fake)
    {
        fullscreenSupported = fsSupport;
        fakeFullscreen = fake && MVGameControllerBase.WebPlayAsTouch;
        ScreenSizeOptimizer.UpdateOriginalSizeIfNecessary();
        initialized = true;
    }

    private static void UpdateFullscreenIfApplicable() { }

    public static ValueTuple<int, int> GetWidthHeight(MVOrientation orientation, int widthInput, int heightInput)
    {
        int num = Mathf.Max(widthInput, heightInput);
        int num2 = Mathf.Min(widthInput, heightInput);
        if (orientation == MVOrientation.LandscapeLeft || orientation == MVOrientation.LandscapeRight)
        {
            return new ValueTuple<int, int>(num, num2);
        }
        return new ValueTuple<int, int>(num2, num);
    }

    public static void LateUpdate()
    {
        if (!WaitingForFullscreenChange)
        {
            return;
        }
        bool flag = Screen.currentResolution.width != Screen.width || Screen.currentResolution.height != Screen.height;
        if (flag && fullScreen && !fakeFullscreen)
        {
            return;
        }
        if (Screen.fullScreen == fullScreen && fullscreenSupported)
        {
            OnFullScreenChange?.Invoke(Screen.fullScreen);
        }
        else if (fakeFullscreen)
        {
            OnFullScreenChange?.Invoke(fullScreen);
        }
        else if (!fullscreenSupported)
        {
            Debug.LogError("Fullscreen not supported and not using fake fullscreen, ignoring this");
        }
        if (!fullScreen)
        {
            WindowFrame.Restore();
        }
        WaitingForFullscreenChange = false;
    }

    public static bool AllowFullscreenChange()
    {
        return !(BrowserComm.BrowserName == "Microsoft Internet Explorer") || BrowserComm.BrowserVersion < 8;
    }

    private static bool IsFullscreenSupported()
    {
        return AllowFullscreenChange() && fullscreenSupported;
    }
}
