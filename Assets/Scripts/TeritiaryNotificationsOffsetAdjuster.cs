using System;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class TeritiaryNotificationsOffsetAdjuster : MonoBehaviour
{
    [SerializeField]
    private float topPaddingInMenu = 40f;
    [SerializeField]
    private float topPaddingInGame = 190f;
    [SerializeField]
    private float bottomPaddingInMenu = 40f;
    [SerializeField]
    private float bottomPaddingInMenuGamePass = 380f;
    [SerializeField]
    private float bottomPaddingInGame = 650f;
    [SerializeField]
    private float rectWidth = 1500f;
    [SerializeField]
    private float rectWidthWithChat = 450f;
    private RectTransform rectTransform;

    public TeritiaryNotificationsOffsetAdjuster() { }

    private void Start()
    {
        rectTransform = base.transform as RectTransform;
        if (MVGameControllerBase.PlayModeUI != null)
        {
            OnIsPausedStateChange(MVGameControllerBase.PlayModeUI.IsInPauseMenu);
            IPlayModeUI playModeUI = MVGameControllerBase.PlayModeUI;
            playModeUI.IsPausedStateChange = (Action<bool>)Delegate.Combine(playModeUI.IsPausedStateChange, new Action<bool>(OnIsPausedStateChange));
            IPlayModeUI playModeUI2 = MVGameControllerBase.PlayModeUI;
            playModeUI2.IsChatConsoleStateChange = (Action<ChatConsoleMode>)Delegate.Combine(playModeUI2.IsChatConsoleStateChange, new Action<ChatConsoleMode>(OnIsChatConsoleStateChange));
        }
    }

    private void OnIsPausedStateChange(bool isPaused)
    {
        bool flag = GamePassesManager.GamePassesActive && GamePassProgressionController.IsProgressionEnabled;
        float num = (isPaused ? topPaddingInMenu : topPaddingInGame);
        float num2 = ((!isPaused) ? bottomPaddingInGame : (flag ? bottomPaddingInMenuGamePass : bottomPaddingInMenu));
        rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, 0f - num);
        rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, 0f - num - num2);
    }

    private void OnIsChatConsoleStateChange(ChatConsoleMode mode)
    {
        float x = ((mode == ChatConsoleMode.ChatPlayMode) ? rectWidthWithChat : rectWidth);
        rectTransform.sizeDelta = new Vector2(x, rectTransform.sizeDelta.y);
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.PlayModeUI != null)
        {
            IPlayModeUI playModeUI = MVGameControllerBase.PlayModeUI;
            playModeUI.IsPausedStateChange = (Action<bool>)Delegate.Remove(playModeUI.IsPausedStateChange, new Action<bool>(OnIsPausedStateChange));
            IPlayModeUI playModeUI2 = MVGameControllerBase.PlayModeUI;
            playModeUI2.IsChatConsoleStateChange = (Action<ChatConsoleMode>)Delegate.Remove(playModeUI2.IsChatConsoleStateChange, new Action<ChatConsoleMode>(OnIsChatConsoleStateChange));
        }
    }
}
