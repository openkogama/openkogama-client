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
        ConsoleDragAndTapHandler enterChatButton = EnterChatButton;
        enterChatButton.OnClick = (UnityAction)Delegate.Combine(enterChatButton.OnClick, new UnityAction(OnChatModeTapped));
        SayChatBubbleVisibilityManager.OnSayChatMessageHeard = (Action<Dictionary<object, object>>)Delegate.Combine(SayChatBubbleVisibilityManager.OnSayChatMessageHeard, new Action<Dictionary<object, object>>(OnSayChatMessageHeard));
        chatConsoleModes = UnityEngine.Object.Instantiate(chatConsoleModes, transform.parent, worldPositionStays: false);
        transform.SetAsLastSibling();
        chatConsoleModes.Set(ChatConsoleMode.ChatLobbyMode, ref rectTransform);
        UpdateLockedState();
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

    public void OnIsPausedStateChange(bool inLobbyState)
    {
        if (chatConsoleModes.ChatConsoleMode == ChatConsoleMode.ChatLobbyMode && !inLobbyState)
        {
            SetMode(ChatConsoleMode.PlayMode);
        }
        else
        {
            SetMode(ChatConsoleMode.ChatLobbyMode);
        }
    }

    private void SetMode(ChatConsoleMode chatConsoleMode)
    {
        switch (chatConsoleMode)
        {
        case ChatConsoleMode.ChatLobbyMode:
            rectTransform.gameObject.SetActive(value: false);
            break;
        case ChatConsoleMode.ChatPlayMode:
            rectTransform.gameObject.SetActive(value: true);
            EnterChatButton.SetScrollingEnabled(scrollEnabled: true);
            PromptRegisterForChatIfApplicable();
            InputAreaRoot.gameObject.SetActive(!chatLocked);
            minimizeChat.gameObject.SetActive(value: true);
            expandChat.gameObject.SetActive(value: false);
            break;
        case ChatConsoleMode.PlayMode:
            rectTransform.gameObject.SetActive(value: true);
            EnterChatButton.SetScrollingEnabled(scrollEnabled: false);
            InputAreaRoot.gameObject.SetActive(value: false);
            minimizeChat.gameObject.SetActive(value: false);
            expandChat.gameObject.SetActive(value: true);
            break;
        }
        chatConsoleModes.Set(chatConsoleMode, ref rectTransform);
        ScrollRect.verticalNormalizedPosition = 0f;
    }
}
