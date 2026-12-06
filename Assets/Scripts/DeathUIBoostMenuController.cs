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

    public void Initialize() { }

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
            MVGameControllerBase.PlayModeUI.IsInLobby = true;
        }
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.OnChange -= OnAvatarStateChanged;
        }
    }

    private void Update() { }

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

    private void OnRespawn() { }
    private void ReadyToSpawn(bool promotionPushedToStack, bool withAd) { }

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
