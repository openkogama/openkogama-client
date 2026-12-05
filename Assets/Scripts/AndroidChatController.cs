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

    public void Initialize() { }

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
    private void SetMode(ChatConsoleMode chatConsoleMode) { }
}
