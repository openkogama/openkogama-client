using System;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class TeritiaryNotificationsOffsetAdjuster : MonoBehaviour
{
    [SerializeField]
    private float topPaddingInMenu;
    [SerializeField]
    private float topPaddingInGame;
    [SerializeField]
    private float bottomPaddingInMenu;
    [SerializeField]
    private float bottomPaddingInMenuGamePass;
    [SerializeField]
    private float bottomPaddingInGame;
    [SerializeField]
    private float rectWidth;
    [SerializeField]
    private float rectWidthWithChat;
    private RectTransform rectTransform;

    public TeritiaryNotificationsOffsetAdjuster() { }

    private void Start() { }
    private void OnIsPausedStateChange(bool isPaused) { }
    private void OnIsChatConsoleStateChange(ChatConsoleMode mode) { }
    private void OnDestroy() { }
}
