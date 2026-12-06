using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChatControllerUGUI : ChatControllerBase
{
    [SerializeField]
    private RectTransform inputAreaDeactivated;
    [SerializeField]
    private InputField inputField;
    [SerializeField]
    private CanvasGroup canvasGroup;
    [SerializeField]
    private Color killMessageColor;
    [SerializeField]
    private VerticalLayoutGroup textGroup;
    private bool waitForLocalPlayerReady;
    private bool shouldUpdateFade;
    private float startTime;
    private const float TimeBeforeFade = 10f;
    private const float FadeTime = 1f;
    private float currFade;
    private bool currentlyInLobbyState;

    public ChatControllerUGUI() { }

    protected override void DoAwake() { }
    protected override void DoStart() { }

    public void SubscribeToMessages()
    {
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Combine(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(ReceiveMessage));
    }

    private void WarnForSpam()
    {
        AddLine(TM._("Warning: You are sending too many messages, please wait a few moments before sending again."));
    }

    public void Initialize()
    {
        waitForLocalPlayerReady = true;
        if (MVGameControllerBase.Game.LocalPlayer.IsReady)
        {
            InitializeReady();
        }
    }

    private void InitializeReady()
    {
        waitForLocalPlayerReady = false;
        transform.SetAsLastSibling();
        ChatFocusChanged(MVGameControllerBase.GameMode != MVGameMode.Edit);
        if (MVGameControllerBase.GameMode == MVGameMode.Play)
        {
            shouldUpdateFade = false;
            inputField.ActivateInputField();
        }
        enterChatButton.gameObject.SetActive(!MVGameControllerBase.IsTouristSession);
        inputAreaRoot.gameObject.SetActive(!MVGameControllerBase.IsTouristSession);
        inputAreaDeactivated.gameObject.SetActive(MVGameControllerBase.IsTouristSession);
        currentlyInLobbyState = true;
        if (MVGameControllerBase.GameMode == MVGameMode.Edit)
        {
            inputField.DeactivateInputField();
            messageController.OnInputFocusChange(isFocused: false);
        }
        SayChatBubbleVisibilityManager.OnSayChatMessageHeard = (Action<Dictionary<object, object>>)Delegate.Combine(SayChatBubbleVisibilityManager.OnSayChatMessageHeard, new Action<Dictionary<object, object>>(OnSayChatMessageHeard));
    }

    protected override void UpdateLockedState() { }

    private void Update()
    {
        if (waitForLocalPlayerReady)
        {
            if (MVGameControllerBase.Game.LocalPlayer.IsReady)
            {
                InitializeReady();
            }
            return;
        }
        if (inputField.isFocused)
        {
            UpdateFadeTime();
        }
        if (shouldUpdateFade && Time.time - startTime >= 10f)
        {
            currFade += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, currFade);
            if (currFade >= 1f)
            {
                shouldUpdateFade = false;
                canvasGroup.blocksRaycasts = false;
            }
        }
    }

    private void ChatHotkeyPressed()
    {
        if (!inputField.isFocused)
        {
            if (promptRegisterForChat && MVGameControllerBase.IsTouristSession)
            {
                promptRegisterForChat = false;
                NotificationController.PushNotification(NotificationType.RegisterToChat);
            }
            ChatFocusChanged(enterChatMode: true);
        }
    }

    public void ChatFocusChanged(bool enterChatMode)
    {
        if (enterChatMode)
        {
            inputAreaRoot.gameObject.SetActive(!MVGameControllerBase.IsTouristSession);
            inputAreaDeactivated.gameObject.SetActive(MVGameControllerBase.IsTouristSession);
            inputField.ActivateInputField();
            messageController.OnInputFocusChange(isFocused: true);
        }
        else
        {
            bool flag = MVGameControllerBase.EditModeUI != null && !MVGameControllerBase.EditModeUI.IsInPlayInEditMode;
            messageController.OnInputFocusChange(isFocused: false);
            if (!currentlyInLobbyState || flag)
            {
                inputField.DeactivateInputField();
                inputAreaDeactivated.gameObject.SetActive(!flag);
                inputAreaRoot.gameObject.SetActive(flag);
            }
        }
        shouldUpdateFade = true;
        UpdateFadeTime();
        if (MVGameControllerBase.GameMode == MVGameMode.Play)
        {
            shouldUpdateFade = !currentlyInLobbyState;
        }
    }

    public void UpdateFadeTime()
    {
        if (MVGameControllerBase.JoinState == MVJoinState.Playing)
        {
            canvasGroup.alpha = 1f;
            currFade = 0f;
            startTime = Time.time;
            canvasGroup.blocksRaycasts = true;
        }
    }

    private void ScrollbarChanged(Vector2 value)
    {
        shouldUpdateFade = true;
        if (MVGameControllerBase.GameMode == MVGameMode.Play)
        {
            shouldUpdateFade = !currentlyInLobbyState;
        }
        UpdateFadeTime();
    }

    public void OnInGameMenuStateChange(bool cursorLocked) { }
    protected override void AddLine(string text) { }

    private void OnEnable()
    {
        shouldUpdateFade = true;
        UpdateFadeTime();
    }
}
