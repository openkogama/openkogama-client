using System;
using System.Collections.Generic;
using UnityEngine;

public class ChatBubbleController : MonoBehaviour
{
    private Dictionary<int, ChatBubble> chatBubbleList;

    public ChatBubbleController() { }

    private void Start()
    {
        ChatBubbleManager.OnShowChatBubble = (Action<string, string, int, ChatAnchor>)Delegate.Combine(ChatBubbleManager.OnShowChatBubble, new Action<string, string, int, ChatAnchor>(ShowChatBubble));
        chatBubbleList = new Dictionary<int, ChatBubble>();
    }

    private void ShowChatBubble(string text, string senderName, int anchorId, ChatAnchor chatBubbleAnchor)
    {
        if (!(gameObject == null) && gameObject.activeInHierarchy)
        {
            if (!chatBubbleList.ContainsKey(anchorId))
            {
                ChatBubble chatBubble = UnityEngine.Object.Instantiate(PrefabPool.Instance.ChatBubble, transform, worldPositionStays: true);
                chatBubble.transform.localScale = Vector3.one;
                chatBubble.SetSenderName(senderName);
                chatBubbleList.Add(anchorId, chatBubble);
                chatBubbleAnchor.BindAttachedBubble(chatBubbleList[anchorId], senderName);
            }
            if (chatBubbleList[anchorId].IsActive)
            {
                chatBubbleList[anchorId].BindMessageValue(text);
            }
            chatBubbleList[anchorId].RectTransform.SetAsLastSibling();
        }
    }
}
