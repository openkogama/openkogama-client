using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeathUIBoostMenuController : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text restartText;
    [SerializeField]
    private NotificationFade fader;
    [SerializeField]
    private NotificationFade buttonFader;
    [SerializeField]
    private NotificationFade resetButtonFader;
    [SerializeField]
    private NotificationFade boostFader;
    [SerializeField]
    private NotificationFade menuButtonFader;
    [SerializeField]
    private Image readyToPlayTimerFill;
    [SerializeField]
    private PointerDownController respawnButton;
    [SerializeField]
    private PointerDownController resetButton;
    [SerializeField]
    private BoostMenuController boostMenu;
    [SerializeField]
    private ContinueTierBoostPopup continueTierBoostPopupPrefab;
    [SerializeField]
    private ContinueButtonLockCursor continueButtonLockCursor;
    [SerializeField]
    private Image adIcon;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private float startTime;
    private readonly float timeUntilGhostMode = 2f;
    private bool shouldPop;
    private bool wantsToPlay;
    private bool isGhost;

    public DeathUIBoostMenuController() { }

    public void Initialize()
    {
        if (timeUntilGhostMode <= 0f)
        {
            readyToPlayTimerFill.gameObject.SetActive(value: false);
            if (MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleMode.Value != SpawnRoleModeType.Hidden)
            {
                MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.SpawnAsGhost();
            }
            isGhost = true;
        }
        startTime = Time.time;
        fader.Activate();
        fader.ShouldHideWhenDone = false;
        EmbeddedSiteConfigData currentSiteData = embeddedPlayerConfig.GetCurrentSiteData();
        bool flag = !currentSiteData.showTouristPromotion && MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest && currentSiteData.showPlayButtonAd;
        adIcon.gameObject.SetActive(flag && !currentSiteData.noPlayButtonVideoIcon);
        readyToPlayTimerFill.gameObject.SetActive(!flag);
        respawnButton.Initialize(OnRespawn);
        resetButton.Initialize(OnResetToSpawnPoint);
        MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.OnChange += OnAvatarStateChanged;
        boostMenu.Initialize();
        MVCheckpoint checkpoint = MVGameControllerBase.Game.LocalPlayer.GetCheckpoint();
        buttonFader.Activate();
        buttonFader.PauseAt(0f);
        if (checkpoint != null)
        {
            restartText.text = "Respawning at checkpoint...";
            return;
        }
        resetButtonFader.gameObject.SetActive(value: false);
        restartText.text = "Respawning at start...";
    }

    public void OpenMenu()
    {
        if (buttonFader.IsPaused)
        {
            if (!isGhost)
            {
                MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.SpawnAsGhost();
                isGhost = true;
            }
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Pop();
            });
            MVGameControllerBase.PlayModeUI.IsInPauseMenu = true;
        }
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.OnChange -= OnAvatarStateChanged;
        }
    }

    private void Update()
    {
        float num = 1f - (Time.time - startTime) / timeUntilGhostMode;
        readyToPlayTimerFill.fillAmount = num;
        bool isBlocked = false;
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            isBlocked = x.IsUIElementBlocked(gameObject);
        });
        if (shouldPop && !isBlocked)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Pop();
            });
        }
        if (!isGhost && num <= 0f)
        {
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.SpawnAsGhost();
            isGhost = true;
        }
        if (wantsToPlay && num <= 0f)
        {
            wantsToPlay = false;
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Pop();
            });
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.EnterPlayingState();
        }
    }

    private void OnEnable()
    {
        buttonFader.Activate();
        buttonFader.PauseAt(0f);
    }

    private void OnResetToSpawnPoint()
    {
        MVGameControllerBase.Game.LocalPlayer.ResetCheckpoint();
        restartText.text = "Respawning at start...";
        if (MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleMode.Value == SpawnRoleModeType.Hidden)
        {
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.SetToSpawnPoint();
        }
        OnRespawn();
    }

    private void OnRespawn()
    {
        float num = 1f - (Time.time - startTime) / timeUntilGhostMode;
        if (num <= 0f && buttonFader.IsPaused)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IDeathPromotionSelector x, BaseEventData y) =>
            {
                x.TryShowPromotionOrAd(ReadyToSpawn);
            });
            respawnButton.gameObject.SetActive(value: false);
        }
    }

    private void ReadyToSpawn(bool promotionPushedToStack, bool withAd)
    {
        float num = 1f - (Time.time - startTime) / timeUntilGhostMode;
        Debug.Log(string.Format("ReadyToSpawn.\nPromotion Pushed To Stack: ${0}\nWith Ad: {1}\nProgress Value: {2}", promotionPushedToStack, withAd, num));
        if (MVGameControllerBase.LocalPlayer.SpawnRoleDataMediator.SpawnRoleMode.Value == SpawnRoleModeType.Dead || num > 0f)
        {
            buttonFader.Unpause();
            resetButtonFader.Activate();
            boostFader.Activate();
            menuButtonFader.Activate();
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.SetRespawnWhenPossible();
            wantsToPlay = true;
        }
        else
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Pop();
            });
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.EnterPlayingState();
        }
    }

    private void LockCursorAndPop()
    {
        MVGameControllerDesktop.LockCursorManager.CursorLock = true;
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.EnterPlayingState();
    }

    private void OnAvatarStateChanged(SpawnRoleModeType mode)
    {
        if (mode != SpawnRoleModeType.Hidden && mode != SpawnRoleModeType.Dead)
        {
            shouldPop = true;
        }
    }
}
