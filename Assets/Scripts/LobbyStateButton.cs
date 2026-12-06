using System;
using System.Collections.Generic;
using Assets.Scripts.AdIntegration;
using MV.Common;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LobbyStateButton : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private TeamMenu teamMenuPrefab;
    [SerializeField]
    private WinningConditionBriefing winningConditionBriefingMenu;
    [SerializeField]
    private SpawnRoleMenu spawnRoleMenuPrefab;
    [SerializeField]
    private Image countdownFill;
    [SerializeField]
    private UnityEngine.UI.Button lobbyStateButton;
    [SerializeField]
    private LevelRewardsLobbyState levelRewards;
    [SerializeField]
    private ContinueButtonLockCursor continueScreenPrefab;
    [SerializeField]
    private GamePassesTextBubble signupToRemoveAds;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private bool shouldUpdateFillImage;
    private bool isMoveOverButton;
    private bool showingAdSprite;
    private bool shouldPop;
    private bool isInAd;

    public bool ShouldPop
    {
        set
        {
            shouldPop = value;
        }
    }

    private bool IsRoundEnded => MVGameControllerBase.Game.NetworkGameStateListener.CurrentGameState == MVGameStateType.RoundEnded;

    public LobbyStateButton() { }

    private void Start() { }
    private void Update() { }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && isMoveOverButton)
        {
            OnPressPlay();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isMoveOverButton = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMoveOverButton = false;
    }

    public void OnPressPlay() { }
    private void PressPlayWithCallback(Action<InterstitialAdResult> callback) { }

    private void OnShowAdFinishedSpawnRolesPresent(InterstitialAdResult result)
    {
        if (IsRoundEnded)
        {
            lobbyStateButton.interactable = false;
        }
        else
        {
            CreateSpawnRoleSelectionMenu();
        }
    }

    private void OnShowAdFinishedEnterPlaymode(InterstitialAdResult result)
    {
        DoLockCursor();
    }

    private void PopThenLockCursor()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
        DoLockCursor();
    }

    private void DoLockCursor()
    {
        if (IsRoundEnded)
        {
            lobbyStateButton.interactable = false;
            LockCursor();
        }
        else
        {
            StartPlaying();
        }
    }

    public void CancelEnterPlay()
    {
        lobbyStateButton.interactable = true;
    }

    private void OnCountDownEnd()
    {
        if (!lobbyStateButton.interactable)
        {
            lobbyStateButton.interactable = true;
            List<MVWorldObjectClient> worldObjectsByType = MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObjectsByType(WorldObjectType.AvatarSpawnRoleCreator);
            bool flag = worldObjectsByType.Count > 0;
            if (MVGameControllerBase.Game.TeamManager.TeamCount() > 1)
            {
                CreateTeamMenu();
            }
            else if (flag)
            {
                CreateSpawnRoleSelectionMenu();
            }
            else
            {
                StartPlaying();
            }
        }
    }

    private void StartPlaying()
    {
        if (!FirstTimePressPlayController.HaveBeenPressed)
        {
            FirstTimePressPlayController.OnFirstTimePlayIsPressed();
        }
        if (!MVGameControllerDesktop.LockCursorManager.CursorLock)
        {
            MVGameControllerDesktop.LockCursorManager.CursorLock = true;
        }
        else
        {
            MVGameControllerBase.PlayModeUI.IsInLobby = false;
        }
    }

    private void LockCursor()
    {
        MVGameControllerDesktop.LockCursorManager.CursorLockWithoutCallback = true;
    }

    private void OnEnable()
    {
        lobbyStateButton.interactable = true;
    }

    private void CreateTeamMenu()
    {
        if (shouldPop)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Pop();
            });
        }
        TeamMenu newTeamMenu = UnityEngine.Object.Instantiate(teamMenuPrefab);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(newTeamMenu.gameObject, UIPushOption.HideAll | UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
        });
    }

    private void CreateSpawnRoleSelectionMenu()
    {
        if (shouldPop)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Pop();
            });
        }
        SpawnRoleMenu spawnRoleMenu = UnityEngine.Object.Instantiate(spawnRoleMenuPrefab);
        spawnRoleMenu.Initialize(MVGameControllerBase.LocalPlayer.Team);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(spawnRoleMenu.gameObject, UIPushOption.HideAll | UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
        });
    }

    private void CreateBriefing(WinningConditionType winCon)
    {
        if (shouldPop)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Pop();
            });
        }
        WinningConditionBriefing winConMenu = UnityEngine.Object.Instantiate(winningConditionBriefingMenu);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(winConMenu.gameObject, UIPushOption.HideAll | UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
        });
        winConMenu.Initialize(winCon);
    }
}
