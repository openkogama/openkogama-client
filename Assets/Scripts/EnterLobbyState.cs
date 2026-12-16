using System;
using UnityEngine;

public class EnterLobbyState : MonoBehaviour
{
    public EnterLobbyState() { }

    public void LobbyState()
    {
        MVGameControllerBase.PlayModeUI.IsInPauseMenu = true;
    }

    public void ResetGame() { }
}
