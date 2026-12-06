using System;

public static class ChatBubbleManager
{
    public static Action<string, string, int, ChatAnchor> OnShowChatBubble;

    public static void ShowChatBubble(string text, string senderName, int anchorId, ChatAnchor chatBubbleAnchor)
    {
        if (OnShowChatBubble != null)
        {
            OnShowChatBubble(text, senderName, anchorId, chatBubbleAnchor);
        }
    }
}
