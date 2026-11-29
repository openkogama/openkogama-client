using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayButton : PlayButtonBase, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
{
    [SerializeField]
    private TimedPlayReward timedPlayReward;
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private bool shouldConfirmPlay;
    [SerializeField]
    private ContinueButtonLockCursor continueButtonPrefab;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private bool isMouseOver;
    public Action OnPlayButtonPressed;

    public PlayButton() { }

    public void OnPointerUp(PointerEventData eventData) { }
    public void OnPointerDown(PointerEventData eventData) { }
    public void OnPointerEnter(PointerEventData eventData) { }
    public void OnPointerExit(PointerEventData eventData) { }
    public void Play() { }
    private void OnPromotionShown(bool promotionShown, bool withAd) { }
    private void OnContinuePressed() { }
    private void HandlePlayPress() { }
    private void ConfirmPlay() { }
    private void Update() { }
    private void OnEnable() { }
    protected virtual bool HandlePlayAvailable() { return default; }
    protected override void OnCountDownEnd() { }
}
