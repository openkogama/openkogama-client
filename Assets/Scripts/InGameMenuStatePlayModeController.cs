using System;
using MV.Common;
using UnityEngine;

public class InGameMenuStatePlayModeController : MonoBehaviour
{
    private bool isInMenu = true;
    private DesktopInGameGUIController inGameController;
    private RectTransform lobbyMenu;
    private InGameMenu inGameMenu;
    private ChatControllerUGUI chatController;

    public InGameMenuStatePlayModeController() { }

    public void Initialize(DesktopInGameGUIController inGameController, RectTransform lobbyMenuTransform, InGameMenu inGameMenu, ChatControllerUGUI chatController)
    {
        GameEventManager.GameStateManager gameState = MVGameControllerBase.GameEventManager.GameState;
        gameState.OnEnableLobbyState = (Action)Delegate.Combine(gameState.OnEnableLobbyState, new Action(EnableLobbyState));
        GameEventManager.GameStateManager gameState2 = MVGameControllerBase.GameEventManager.GameState;
        gameState2.OnDisableLobbyState = (Action)Delegate.Combine(gameState2.OnDisableLobbyState, new Action(DisableLobbyState));
        IPlayModeUI playModeUI = MVGameControllerBase.PlayModeUI;
        playModeUI.IsPausedStateChange = (Action<bool>)Delegate.Combine(playModeUI.IsPausedStateChange, new Action<bool>(UpdateInGameMenuState));
        this.inGameController = inGameController;
        lobbyMenu = lobbyMenuTransform;
        this.inGameMenu = inGameMenu;
        this.chatController = chatController;
        SetObjectToInGameMenuState(isInMenu);
    }

    private void UpdateInGameMenuState(bool isEnteringMenu)
    {
        if (!isEnteringMenu)
        {
            if (isInMenu)
            {
                SetObjectToInGameMenuState(isInMenu: false);
                if ((MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleMode.Value & SpawnRoleModeType.Hidden) != 0)
                {
                    MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.EnterPlayingState();
                }
            }
        }
        else if (!isInMenu)
        {
            MVGameControllerDesktop.CursorLock(val: false);
            SetObjectToInGameMenuState(isInMenu: true);
        }
    }

    private void SetObjectToInGameMenuState(bool isInMenu)
    {
        this.isInMenu = isInMenu;
        if (isInMenu)
        {
            ActivateInGameMenuState();
        }
        else
        {
            DeactivateInGameMenuState();
        }
    }

    private void ActivateInGameMenuState()
    {
        lobbyMenu.gameObject.SetActive(MVGameControllerBase.PlayModeUI.IsInLobby);
        inGameMenu.gameObject.SetActive(!MVGameControllerBase.PlayModeUI.IsInLobby);
        inGameController.gameObject.SetActive(value: false);
        chatController.OnInGameMenuStateChange(cursorLocked: false);
    }

    private void DeactivateInGameMenuState()
    {
        lobbyMenu.gameObject.SetActive(value: false);
        inGameMenu.gameObject.SetActive(value: false);
        inGameController.gameObject.SetActive(value: true);
        chatController.OnInGameMenuStateChange(cursorLocked: true);
        MVGameControllerBase.PlayModeUI.IsInLobby = false;
    }

    private void EnableLobbyState()
    {
        if (!lobbyMenu.gameObject.activeSelf)
        {
            MVGameControllerBase.PlayModeUI.IsInLobby = true;
        }
    }

    private void DisableLobbyState()
    {
        MVGameControllerBase.PlayModeUI.IsInLobby = false;
        if (lobbyMenu.gameObject.activeSelf)
        {
            lobbyMenu.gameObject.SetActive(value: false);
            inGameMenu.gameObject.SetActive(value: true);
        }
    }
}
