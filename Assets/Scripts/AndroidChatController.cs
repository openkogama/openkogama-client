using System;
using UnityEngine;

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
    public void OnChatModeTapped() { }
    public void OnIsPausedStateChange(bool inLobbyState) { }
    private void SetMode(ChatConsoleMode chatConsoleMode) { }
}
