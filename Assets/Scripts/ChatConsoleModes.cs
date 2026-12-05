using System;
using System.Collections.Generic;
using UnityEngine;

public class ChatConsoleModes : MonoBehaviour
{
    [SerializeField]
    private List<ChatConsoleModeDef> chatConsoleModeDefs = new List<ChatConsoleModeDef>();
    private ChatConsoleMode chatConsoleMode;

    public ChatConsoleMode ChatConsoleMode => chatConsoleMode;

    public ChatConsoleModes() { }

    public void Set(ChatConsoleMode chatConsoleMode, ref RectTransform rectTransform)
    {
        this.chatConsoleMode = chatConsoleMode;
        foreach (ChatConsoleModeDef chatConsoleModeDef in chatConsoleModeDefs)
        {
            if (chatConsoleModeDef.ChatConsoleMode == chatConsoleMode)
            {
                chatConsoleModeDef.Set(ref rectTransform);
                break;
            }
        }
    }
}
