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

    private void Start()
    {
        if (!WinningConditionControl.TryGetPrioritizedWinCondition(out var _))
        {
            countdownFill.enabled = true;
            shouldUpdateFillImage = true;
        }
        else
        {
            countdownFill.enabled = false;
        }
        if (MVClientSettings.PlayButtonAdsEnabled && MVGameControllerBase.EditModeUI == null && embeddedPlayerConfig.GetCurrentSiteData().showPlayButtonAd && MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest)
        {
            Debug.Log("Lobby state button interstitial.");
            countdownFill.enabled = false;
            shouldUpdateFillImage = false;
            if (!embeddedPlayerConfig.GetCurrentSiteData().noPlayButtonVideoIcon)
            {
                showingAdSprite = true;
            }
        }
    }

    private void Update()
    {
        bool flag = MVGameControllerBase.Game.NetworkGameStateListener.CurrentGameState == MVGameStateType.RoundEnded;
        bool flag2 = MVClientSettings.PlayButtonAdsEnabled && MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest && embeddedPlayerConfig.GetCurrentSiteData().showPlayButtonAd && !embeddedPlayerConfig.GetCurrentSiteData().noPlayButtonVideoIcon;
        if (flag2 != showingAdSprite)
        {
            showingAdSprite = flag2;
        }
        if (flag && shouldUpdateFillImage)
        {
            countdownFill.fillAmount = MVGameControllerBase.Game.NetworkGameStateListener.CountdownInPercentage;
            if (!countdownFill.gameObject.activeSelf)
            {
                countdownFill.gameObject.SetActive(value: true);
            }
        }
        else if (countdownFill.gameObject.activeSelf)
        {
            OnCountDownEnd();
            countdownFill.gameObject.SetActive(value: false);
        }
        if (!flag)
        {
            OnCountDownEnd();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && IsOver(eventData))
        {
            OnPressPlay();
        }
    }

    private bool IsOver(PointerEventData eventData)
    {
        GameObject target = eventData.pointerCurrentRaycast.gameObject;
        return isMoveOverButton || (target != null && target.transform.IsChildOf(transform));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isMoveOverButton = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMoveOverButton = false;
    }

    public void OnPressPlay()
    {
        bool hasGameWinningCondition = WinningConditionControl.TryGetPrioritizedWinCondition(out var winCon);
        bool flag = MVGameControllerBase.Game.WorldObjectClientManager.GetWorldObjectsByType(WorldObjectType.AvatarSpawnRoleCreator).Count > 0;
        if (MVGameControllerBase.LocalPlayer.IsAdmin && MVGameControllerBase.LocalPlayer.PlayerState == PlayerGameState.Observer)
        {
            MVGameControllerBase.OperationRequests.Observe(observe: false);
        }
        if (MVGameControllerBase.Game.TeamManager.TeamCount() > 1)
        {
            PressPlayWithCallback((InterstitialAdResult result) =>
            {
                if (IsRoundEnded && !hasGameWinningCondition)
                {
                    lobbyStateButton.interactable = false;
                }
                else
                {
                    CreateTeamMenu();
                }
            });
        }
        else if (hasGameWinningCondition)
        {
            PressPlayWithCallback((InterstitialAdResult result) =>
            {
                CreateBriefing(winCon);
            });
        }
        else if (flag)
        {
            PressPlayWithCallback(OnShowAdFinishedSpawnRolesPresent);
        }
        else
        {
            PressPlayWithCallback(OnShowAdFinishedEnterPlaymode);
        }
    }

    private void PressPlayWithCallback(Action<InterstitialAdResult> callback)
    {
        if (MVClientSettings.PlayButtonAdsEnabled && MVGameControllerBase.EditModeUI == null)
        {
            isInAd = embeddedPlayerConfig.GetCurrentSiteData().showPlayButtonAd;
            if (isInAd)
            {
                MVGameControllerBase.AdManager.RequestInterstitial((InterstitialAdResult result) =>
                {
                    isInAd = false;
                    callback(result);
                }, AdContext.PlayButtonAd);
                return;
            }
        }
        else
        {
            isInAd = false;
        }
        callback(InterstitialAdResult.Done);
    }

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
            MVGameControllerBase.PlayModeUI.IsInPauseMenu = false;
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
