using System;
using Assets.Scripts.AdIntegration;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class ReviveUIHandlerBase : MonoBehaviour
{
    [SerializeField]
    protected UnityEngine.UI.Button continueButton;
    [SerializeField]
    protected UnityEngine.UI.Button declineButton;
    [SerializeField]
    private Image timerFill;
    [SerializeField]
    private UnityEngine.UI.Text timerText;
    [SerializeField]
    protected ContinueButtonLockCursor continuePopup;
    [SerializeField]
    protected RawImage targetTexture;
    [SerializeField]
    protected NotificationPopup errorNotification;
    [SerializeField]
    protected GameObject icon;
    [SerializeField]
    protected GameObject countdown;
    [SerializeField]
    protected GameObject reviveButton;
    protected bool isSubscriber;
    private bool watchAdClicked;
    private float started;
    private float duration;

    protected abstract AdContext AdContext { get; }

    protected ReviveUIHandlerBase() { }

    protected abstract void OnRewardedAdWatched(RewardedAdResult result);
    protected abstract void OnAdFinishedContinue();

    public virtual void Initialize(UnityAction onContinueClicked)
    {
        continueButton.onClick.AddListener(onContinueClicked);
        declineButton.onClick.AddListener(onContinueClicked);
        isSubscriber = MVClientSettings.IsSubscriber;
        reviveButton.SetActive(value: true);
        icon.SetActive(MVGameControllerBase.GameMode != MVGameMode.Edit && MVGameControllerBase.GameMode != MVGameMode.SpaceEdit);
        started = Time.time;
        duration = MVGameControllerBase.LocalPlayer.ReviveTimeout;
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.OnReviveTimeElapsed += ReviveTimeElapsed;
        countdown.SetActive(!isSubscriber);
    }

    private void ReviveTimeElapsed()
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.OnReviveTimeElapsed -= ReviveTimeElapsed;
        if (!watchAdClicked)
        {
            OnRewardedAdWatched(RewardedAdResult.ErrorTimeout);
        }
    }

    protected virtual void Update()
    {
        if (isSubscriber)
        {
            return;
        }
        if (Time.time - started < duration)
        {
            float num = 1f - (Time.time - started) / duration;
            timerFill.fillAmount = num;
            timerText.text = Mathf.FloorToInt(num * duration).ToString();
        }
        else
        {
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.ReviveTimeElapsed();
            enabled = false;
            timerFill.fillAmount = 0f;
            timerText.text = "0";
        }
    }

    protected virtual void RoundEnded(IWinningCondition condition)
    {
        MVNetworkGame game = MVGameControllerBase.Game;
        game.OnWinningConditionFulfilled = (Action<IWinningCondition>)Delegate.Remove(game.OnWinningConditionFulfilled, new Action<IWinningCondition>(RoundEnded));
    }

    protected virtual void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            MVNetworkGame game = MVGameControllerBase.Game;
            game.OnWinningConditionFulfilled = (Action<IWinningCondition>)Delegate.Remove(game.OnWinningConditionFulfilled, new Action<IWinningCondition>(RoundEnded));
            MVGameControllerBase.GameEventManager.AvatarCommandsPlayMode.OnReviveTimeElapsed -= ReviveTimeElapsed;
        }
    }

    public virtual void OnWatchAdClicked()
    {
        MVNetworkGame game = MVGameControllerBase.Game;
        game.OnWinningConditionFulfilled = (Action<IWinningCondition>)Delegate.Combine(game.OnWinningConditionFulfilled, new Action<IWinningCondition>(RoundEnded));
        watchAdClicked = true;
        if (!MVGameControllerBase.WebPlayAsTouch)
        {
            MVGameControllerDesktop.LockCursorManager.CursorLock = false;
        }
        ContinueButtonLockCursor popup = UnityEngine.Object.Instantiate(continuePopup);
        popup.Initialize(OnAdFinishedContinue);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(popup.gameObject, UIPushOption.Blocking | UIPushOption.HideAll, () =>
            {
                ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack z, BaseEventData c) =>
                {
                    z.PopGroups(UIGroupFlags.GameObjectUI | UIGroupFlags.InventoryUI);
                });
            }, UIGroupFlags.Popup);
        });
        if (MVGameControllerBase.EditModeUI == null)
        {
            MVGameControllerBase.AdManager.RequestRewardedAd(OnRewardedAdWatched, AdContext);
        }
        else
        {
            OnRewardedAdWatched(RewardedAdResult.RewardUnlocked);
        }
    }

    public virtual void OnSubscriberClicked()
    {
        ContinueButtonLockCursor popup = UnityEngine.Object.Instantiate(continuePopup);
        popup.Initialize(OnAdFinishedContinue);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(popup.gameObject, UIPushOption.Blocking | UIPushOption.HideAll, () =>
            {
                ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack z, BaseEventData c) =>
                {
                    z.Pop();
                });
            }, UIGroupFlags.Popup);
        });
    }
}
