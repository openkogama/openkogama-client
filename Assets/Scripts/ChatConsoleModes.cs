using System;
using System.Collections.Generic;
using UnityEngine;

public class ChatConsoleModes : MonoBehaviour
{
    [SerializeField]
    private List<ChatConsoleModeDef> chatConsoleModeDefs;
    private ChatConsoleMode chatConsoleMode;

    public ChatConsoleMode ChatConsoleMode { get => default; }

    public ChatConsoleModes() { }

    public void Set(ChatConsoleMode chatConsoleMode, ref RectTransform rectTransform) { }
}
