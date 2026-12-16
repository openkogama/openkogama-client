using System;
using Misc;
using UnityEngine;
using UnityEngine.Events;

public static class FullScreenController
{
    private const bool Debugging = false;
    public static bool fullscreenSupported;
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
        set { }
    }

    static FullScreenController() { }

    public static void Init(int width, int height, bool init) { }
    private static void HandleSupportedFullscreenStateChange() { }
    private static void HandleFakeFullscreenStateChange() { }
    public static void InitSupports(bool fsSupport, bool fake) { }
    private static void UpdateFullscreenIfApplicable() { }
    public static ValueTuple<int, int> GetWidthHeight(MVOrientation orientation, int widthInput, int heightInput) { return default; }
    public static void LateUpdate() { }

    public static bool AllowFullscreenChange()
    {
        return !(BrowserComm.BrowserName == "Microsoft Internet Explorer") || BrowserComm.BrowserVersion < 8;
    }

    private static bool IsFullscreenSupported() { return default; }
}
