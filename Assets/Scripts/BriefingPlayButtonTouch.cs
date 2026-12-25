using UnityEngine;
using MV.Common;
using System;
using UnityEngine.EventSystems;

public class BriefingPlayButtonTouch : PlayButtonTouch
{
    public BriefingPlayButtonTouch() { }

    protected override void OnCountdownEnd()
    {
        StartPlaying();
    }

    public override void OnConfirmPlay()
    {
        bool flag = MVGameControllerBase.Game.NetworkGameStateListener.CurrentGameState == MVGameStateType.RoundEnded;
        bool flag2 = Time.time < MVGameControllerBase.LocalPlayer.RespawnTime;
        if (!flag && !flag2)
        {
            base.OnConfirmPlay();
        }
        else
        {
            button.interactable = false;
        }
    }

    protected override void StartPlaying()
    {
        MVGameControllerBase.PlayModeUI.IsInPauseMenu = false;
        if (MVGameControllerBase.LocalPlayer.SpawnRoleDataMediator.WoId != MVGameControllerBase.LocalPlayer.DefaultSpawnRoleId)
        {
            MVGameControllerBase.LocalPlayer.SetActiveSpawnRole(MVGameControllerBase.LocalPlayer.DefaultSpawnRoleId);
        }
        else if (MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Hidden))
        {
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.EnterPlayingState();
        }
        if (shouldPop)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
            {
                handler.Pop();
            });
        }
    }
}
