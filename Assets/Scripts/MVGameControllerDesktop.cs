using System;
using AdIntegration.Dummy;
using Assets.Scripts.AdIntegration;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;

public class MVGameControllerDesktop : MVGameControllerBase
{
    private const int ReloadFrames = 60;

    [SerializeField]
    private GameObject eventSystem;
    private bool applicationHasFocus = true;
    private ILockCursorManager lockCursorManager;
    private IAdManager adManager = new DummyAdManager();

    private static MVGameControllerDesktop Instance => (MVGameControllerDesktop)MVGameControllerBase.instance;
    public static UnityAction OnApplicationLostFocus { get; set; }
    public static UnityAction OnApplicationRegainedFocus { get; set; }
    public static ILockCursorManager LockCursorManager => Instance.lockCursorManager;
    public static bool IsCursorLock => !MVGameControllerBase.WebPlayAsTouch && Instance.lockCursorManager.CursorLock;
    protected override IAdManager GetAdManager => adManager;

    protected override bool IsPlayingInternal
    {
        get
        {
            if (MVGameControllerBase.JoinState != MVJoinState.Playing)
            {
                return false;
            }
            return MVGameControllerBase.GameSessionData.gameMode == MVGameMode.Play || (MVGameControllerBase.GameSessionData.gameMode == MVGameMode.Edit && MVGameControllerBase.EditModeUI.IsInPlayInEditMode);
        }
    }

    public MVGameControllerDesktop() { }

    public static void CursorLock(bool val, bool withoutCallback = false)
    {
        if (MVGameControllerBase.WebPlayAsTouch)
        {
            return;
        }
        if (withoutCallback)
        {
            Instance.lockCursorManager.CursorLockWithoutCallback = val;
        }
        else
        {
            Instance.lockCursorManager.CursorLock = val;
        }
    }

    protected override void Start()
    {
        base.Start();
#if UNITY_WEBGL && !UNITY_EDITOR
        InitWebGL(developmentMode: false);
        FullScreenController.Init(Screen.width, Screen.height, init: true);
#else
        InitStandAlone(developmentMode: false);
        if (Time.frameCount <= ReloadFrames)
        {
            FullScreenController.FullScreen = false;
            Screen.SetResolution(940, 482, FullScreenMode.Windowed);
        }
        FullScreenController.Init(940, 482, init: true);
        Invoke(nameof(RestoreWindowFrame), 0.5f);
#endif
    }

    private void RestoreWindowFrame()
    {
        WindowFrame.Restore();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        OnApplicationLostFocus = null;
        OnApplicationRegainedFocus = null;
    }

    public static void RegisterPlayModeController(DesktopPlayModeController playModeController)
    {
        Instance.lockCursorManager = playModeController.LockCursorManager;
        MVGameControllerBase.PlayModeUI = playModeController;
        if (MVGameControllerBase.GameMode == MVGameMode.Play)
        {
            Instance.modeController = playModeController;
        }
        else
        {
            ((DesktopEditModeController)Instance.modeController).RegisterPlayModeController(playModeController);
        }
    }

    public static void UnregisterDesktopPlayModeController() { }

    public static void RegisterAvaterEditModeController(DesktopAvatarEditModeController avatarEditModeController)
    {
        Instance.modeController = avatarEditModeController;
    }

    public static void RegisterEditModeController(DesktopEditModeController editModeController)
    {
        Instance.modeController = editModeController;
        MVGameControllerBase.EditModeUI = editModeController;
    }

    public static void UnregisterEditModeController()
    {
        if (MVGameControllerBase.IsAlive)
        {
            Instance.modeController = null;
            MVGameControllerBase.EditModeUI = null;
        }
    }

    protected override void UpdateInternal()
    {
        if (!MVGameControllerBase.IsInitialized)
        {
            Initialize();
            modeController.Initialize();
            LevelingManager.Initialize(MVGameControllerBase.Game.LocalPlayer.ProfileID);
        }
        BackButtonManager.Update();
    }

    protected void OnApplicationFocus(bool focus)
    {
        if (applicationHasFocus != focus)
        {
            applicationHasFocus = focus;
            if (focus && OnApplicationRegainedFocus != null)
            {
                OnApplicationRegainedFocus();
            }
            else if (OnApplicationLostFocus != null)
            {
                OnApplicationLostFocus();
            }
        }
    }

    protected override void HandleApplicationQuit(QuitBaseCallback quitBaseCallback)
    {
        quitBaseCallback?.OnQuit();
        Application.Quit();
    }

    protected override void CleanUp()
    {
        MVGameControllerBase.DeleteScreenPlayerPrefs();
        base.CleanUp();
    }
}
