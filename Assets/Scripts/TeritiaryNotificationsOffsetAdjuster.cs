using System;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class TeritiaryNotificationsOffsetAdjuster : MonoBehaviour
{
    [SerializeField]
    private float topPaddingInMenu = 40f;
    [SerializeField]
    private float topPaddingInGame = 190f;
    [SerializeField]
    private float bottomPaddingInMenu = 40f;
    [SerializeField]
    private float bottomPaddingInMenuGamePass = 380f;
    [SerializeField]
    private float bottomPaddingInGame = 650f;
    [SerializeField]
    private float rectWidth = 1500f;
    [SerializeField]
    private float rectWidthWithChat = 450f;
    private RectTransform rectTransform;

    public TeritiaryNotificationsOffsetAdjuster() { }

    private void Start() { }
    private void OnIsPausedStateChange(bool isPaused) { }
    private void OnIsChatConsoleStateChange(ChatConsoleMode mode) { }
    private void OnDestroy() { }
}
