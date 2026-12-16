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

    public void Play() { }
    private void OnDisable() { }
    private void OnPromotionShown(bool promotionShown, bool withAd) { }

    public virtual void OnConfirmPlay()
    {
        OnPlayButtonPressed?.Invoke();
    }

    private void Update() { }
    protected virtual void StartPlaying() { }
    protected virtual void OnCountdownEnd() { }
}
