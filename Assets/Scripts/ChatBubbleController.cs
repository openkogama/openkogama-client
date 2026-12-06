using System;
using System.Collections.Generic;
using UnityEngine;

public class ChatBubbleController : MonoBehaviour
{
    private Dictionary<int, ChatBubble> chatBubbleList;

    public ChatBubbleController() { }

    private void Start()
    {
        ChatBubbleManager.OnShowChatBubble = (Action<string, int, ChatAnchor>)Delegate.Combine(ChatBubbleManager.OnShowChatBubble, new Action<string, int, ChatAnchor>(ShowChatBubble));
        chatBubbleList = new Dictionary<int, ChatBubble>();
    }

    private void ShowChatBubble(string text, string senderName, int anchorId, ChatAnchor chatBubbleAnchor) { }
}
