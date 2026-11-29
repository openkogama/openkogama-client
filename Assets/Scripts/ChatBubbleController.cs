using System;
using System.Collections.Generic;
using UnityEngine;

public class ChatBubbleController : MonoBehaviour
{
    private Dictionary<int, ChatBubble> chatBubbleList;

    public ChatBubbleController() { }

    private void Start() { }
    private void ShowChatBubble(string text, string senderName, int anchorId, ChatAnchor chatBubbleAnchor) { }
}
