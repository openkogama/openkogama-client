using System;
using Assets.Scripts.AdIntegration;
using UnityEngine;
using UnityEngine.Events;

public class MVGameControllerDesktop : MVGameControllerBase
{
    [SerializeField]
    private GameObject eventSystem;
    private bool applicationHasFocus;
    private ILockCursorManager lockCursorManager;
    private IAdManager adManager;

    private static MVGameControllerDesktop Instance { get => default; }
    public static UnityAction OnApplicationLostFocus { get; set; }
    public static UnityAction OnApplicationRegainedFocus { get; set; }
    public static ILockCursorManager LockCursorManager { get => default; }
    public static bool IsCursorLock { get => default; }
    protected override IAdManager GetAdManager { get => default; }
    protected override bool IsPlayingInternal { get => default; }

    public MVGameControllerDesktop() { }

    public static void CursorLock(bool val, bool withoutCallback = false) { }
    protected override void Start() { }
    protected override void OnDestroy() { }
    public static void RegisterPlayModeController(DesktopPlayModeController playModeController) { }
    public static void UnregisterDesktopPlayModeController() { }
    public static void RegisterAvaterEditModeController(DesktopAvatarEditModeController avatarEditModeController) { }
    public static void RegisterEditModeController(DesktopEditModeController editModeController) { }
    public static void UnregisterEditModeController() { }
    protected override void UpdateInternal() { }
    protected void OnApplicationFocus(bool focus) { }
    protected override void HandleApplicationQuit(QuitBaseCallback quitBaseCallback) { }
    protected override void CleanUp() { }
}
