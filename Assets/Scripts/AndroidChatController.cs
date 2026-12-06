using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AndroidChatController : ChatControllerBase
{
    [SerializeField]
    private ChatConsoleModes chatConsoleModes;
    [SerializeField]
    private RectTransform rectTransform;
    [SerializeField]
    private RectTransform expandChat;
    [SerializeField]
    private RectTransform minimizeChat;

    public AndroidChatController() { }

    public void Initialize()
    {
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Combine(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(ReceiveMessage));
        ConsoleDragAndTapHandler consoleDragAndTapHandler = enterChatButton;
        consoleDragAndTapHandler.OnClick = (UnityAction)Delegate.Combine(consoleDragAndTapHandler.OnClick, new UnityAction(OnChatModeTapped));
        SayChatBubbleVisibilityManager.OnSayChatMessageHeard = (Action<Dictionary<object, object>>)Delegate.Combine(SayChatBubbleVisibilityManager.OnSayChatMessageHeard, new Action<Dictionary<object, object>>(OnSayChatMessageHeard));
        chatConsoleModes = UnityEngine.Object.Instantiate(chatConsoleModes);
        chatConsoleModes.transform.SetParent(transform.parent, worldPositionStays: false);
        messageController.SayChatColor = sayColor;
        transform.SetAsLastSibling();
        enterChatButton.gameObject.SetActive(value: true);
        chatConsoleModes.Set(ChatConsoleMode.ChatLobbyMode, ref rectTransform);
        inputAreaRoot.gameObject.SetActive(!MVGameControllerBase.IsTouristSession);
        SetMode(ChatConsoleMode.ChatLobbyMode);
    }

    public void OnChatModeTapped()
    {
        if (chatConsoleModes.ChatConsoleMode == ChatConsoleMode.ChatPlayMode)
        {
            SetMode(ChatConsoleMode.PlayMode);
        }
        else if (chatConsoleModes.ChatConsoleMode == ChatConsoleMode.PlayMode)
        {
            SetMode(ChatConsoleMode.ChatPlayMode);
        }
    }

    public void OnIsPausedStateChange(bool inLobbyState) { }

    private void SetMode(ChatConsoleMode chatConsoleMode)
    {
        switch (chatConsoleMode)
        {
        case ChatConsoleMode.ChatLobbyMode:
            enterChatButton.SetScrollingEnabled(scrollEnabled: true);
            inputAreaRoot.gameObject.SetActive(!MVGameControllerBase.IsTouristSession);
            minimizeChat.gameObject.SetActive(value: false);
            expandChat.gameObject.SetActive(value: false);
            break;
        case ChatConsoleMode.ChatPlayMode:
            enterChatButton.SetScrollingEnabled(scrollEnabled: true);
            if (promptRegisterForChat && MVGameControllerBase.IsTouristSession)
            {
                promptRegisterForChat = false;
                NotificationController.PushNotification(NotificationType.RegisterToChat);
            }
            inputAreaRoot.gameObject.SetActive(!MVGameControllerBase.IsTouristSession);
            minimizeChat.gameObject.SetActive(value: true);
            expandChat.gameObject.SetActive(value: false);
            break;
        case ChatConsoleMode.PlayMode:
            enterChatButton.SetScrollingEnabled(scrollEnabled: false);
            inputAreaRoot.gameObject.SetActive(value: false);
            minimizeChat.gameObject.SetActive(value: false);
            expandChat.gameObject.SetActive(value: true);
            break;
        }
        chatConsoleModes.Set(chatConsoleMode, ref rectTransform);
        scrollRect.verticalNormalizedPosition = 0f;
    }
}
