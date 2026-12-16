using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class RespawnButton : MonoBehaviour
{
    public RespawnButton() { }

    public void Respawn()
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.KillSelf();
        MVGameControllerBase.PlayModeUI.IsInPauseMenu = false;
    }
}
