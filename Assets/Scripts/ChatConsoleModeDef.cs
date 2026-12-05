using System;
using UnityEngine;

public class ChatConsoleModeDef : MonoBehaviour
{
    [SerializeField]
    public ChatConsoleMode ChatConsoleMode;
    [SerializeField]
    private RectTransform rectTransform;

    public ChatConsoleModeDef() { }

    public void Set(ref RectTransform targetRectTransform)
    {
        targetRectTransform.position = rectTransform.position;
    }
}
