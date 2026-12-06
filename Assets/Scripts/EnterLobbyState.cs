using System;
using UnityEngine;

public class EnterLobbyState : MonoBehaviour
{
    public EnterLobbyState() { }

    public void LobbyState()
    {
        MVGameControllerBase.PlayModeUI.IsInLobby = true;
    }

    public void ResetGame() { }
}
