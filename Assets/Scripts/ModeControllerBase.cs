using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public abstract class ModeControllerBase : MonoBehaviour, IToggleFps, ITogglePlayerIndicators, IPlayModeUI
{
    [SerializeField]
    private GameObject fpsCounterPrefab;
    [SerializeField]
    private LocationIndicatorsManager locationIndicatorsManagerPrefab;
    [SerializeField]
    private Sprite resetGameSprite;
    private GameObject fpsCounter;
    private LocationIndicatorsManager locationIndicatorsManager;
    private bool isInPauseMenu;

    public Action<bool> IsPausedStateChange { get; set; }
    public Action<ChatConsoleMode> IsChatConsoleStateChange { get; set; }
    public bool IsDying { get; set; }
    public bool IsInLobby { get; set; }

    public virtual bool IsInPauseMenu
    {
        get
        {
            return isInPauseMenu;
        }
        set
        {
            if (value != isInPauseMenu)
            {
                isInPauseMenu = value;
                IsPausedStateChange?.Invoke(value);
            }
        }
    }

    protected ModeControllerBase() { }

    public virtual void Initialize()
    {
        MVGameControllerBase.MainCameraManager.Init();
    }

    public virtual void ShowEUseIcon(ShowUseOption option, int woId = 0) { }
    public virtual void HideEUseIcon() { }
    public virtual IGUICrossHair GetCrossHair() { return default; }
    protected bool CannotLeaveEditPlayMode() { return default; }

    public void ToggleFps()
    {
        if (fpsCounter != null)
        {
            Object.Destroy(fpsCounter);
            return;
        }
        fpsCounter = Object.Instantiate(fpsCounterPrefab);
        fpsCounter.transform.SetParent(transform, worldPositionStays: false);
    }

    public void TogglePlayerIndicators() { }

    protected void HandleFpsShortcut()
    {
        if (Input.GetKey(KeyCode.Alpha8) && Input.GetKeyUp(KeyCode.Alpha9))
        {
            ToggleFps();
        }
    }
}
