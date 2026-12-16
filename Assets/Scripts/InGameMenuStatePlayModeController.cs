using System;
using UnityEngine;

public class InGameMenuStatePlayModeController : MonoBehaviour
{
    private bool isInMenu = true;
    private DesktopInGameGUIController inGameController;
    private RectTransform lobbyMenu;
    private InGameMenu inGameMenu;
    private ChatControllerUGUI chatController;

    public InGameMenuStatePlayModeController() { }

    public void Initialize(DesktopInGameGUIController inGameController, RectTransform lobbyMenuTransform, InGameMenu inGameMenu, ChatControllerUGUI chatController) { }
    private void UpdateInGameMenuState(bool isEnteringMenu) { }
    private void SetObjectToInGameMenuState(bool isInMenu) { }
    private void ActivateInGameMenuState() { }
    private void DeactivateInGameMenuState() { }
    private void EnableLobbyState() { }
    private void DisableLobbyState() { }
}
