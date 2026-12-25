using MV.Common;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayButtonTouch : MonoBehaviour
{
    [SerializeField]
    private Image countdownFill;
    [SerializeField]
    private TimedPlayReward timedPlayReward;
    [SerializeField]
    protected bool shouldPop;
    [SerializeField]
    protected UnityEngine.UI.Button button;
    public Action OnPlayButtonPressed;

    public PlayButtonTouch() { }

    public void Play()
    {
        if (timedPlayReward != null && timedPlayReward.IsClaimable)
        {
            timedPlayReward.ClaimReward();
        }
        bool flag = MVGameControllerBase.Game.NetworkGameStateListener.CurrentGameState == MVGameStateType.RoundEnded;
        bool flag2 = Time.time < MVGameControllerBase.LocalPlayer.RespawnTime;
        bool haveBeenPressed = FirstTimePressPlayController.HaveBeenPressed;
        SpawnRoleModeType value = MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleMode.Value;
        bool flag3 = value == SpawnRoleModeType.Dead || value == SpawnRoleModeType.Hidden;
        if (!flag && !flag2)
        {
            if (haveBeenPressed && flag3)
            {
                ExecuteEvents.ExecuteHierarchy(gameObject, null, (IDeathPromotionSelector x, BaseEventData y) =>
                {
                    x.TryShowPromotionOrAd(OnPromotionShown);
                });
            }
            else
            {
                StartPlaying();
            }
        }
        else if (haveBeenPressed && flag3)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IDeathPromotionSelector x, BaseEventData y) =>
            {
                x.TryShowPromotionOrAd(OnPromotionShown);
            });
        }
        else
        {
            button.interactable = false;
        }
        if (!haveBeenPressed)
        {
            FirstTimePressPlayController.OnFirstTimePlayIsPressed();
        }
    }

    private void OnDisable()
    {
        button.interactable = true;
    }

    private void OnPromotionShown(bool promotionShown, bool withAd)
    {
        button.interactable = false;
    }

    public virtual void OnConfirmPlay()
    {
        OnPlayButtonPressed?.Invoke();
    }

    private void Update()
    {
        bool flag = MVGameControllerBase.Game.NetworkGameStateListener.CurrentGameState == MVGameStateType.RoundEnded;
        bool flag2 = Time.time < MVGameControllerBase.LocalPlayer.RespawnTime;
        if (flag)
        {
            countdownFill.fillAmount = MVGameControllerBase.Game.NetworkGameStateListener.CountdownInPercentage;
            if (!countdownFill.enabled)
            {
                countdownFill.enabled = true;
            }
        }
        else if (flag2)
        {
            float num = MVGameControllerBase.LocalPlayer.RespawnTime - Time.time;
            countdownFill.fillAmount = num / MVGameControllerBase.LocalPlayer.RespawnDuration;
            if (!countdownFill.enabled)
            {
                countdownFill.enabled = true;
            }
        }
        else
        {
            if (countdownFill.enabled)
            {
                countdownFill.enabled = false;
            }
            if (!button.interactable)
            {
                OnCountdownEnd();
                button.interactable = true;
            }
        }
    }

    protected virtual void StartPlaying()
    {
        MVGameControllerBase.PlayModeUI.IsInPauseMenu = false;
        if (MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Hidden))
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

    protected virtual void OnCountdownEnd()
    {
        StartPlaying();
    }
}
