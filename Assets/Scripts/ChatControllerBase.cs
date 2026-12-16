using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

public abstract class ChatControllerBase : MonoBehaviour
{
    [field: SerializeField]
    public RectTransform ContentPanel { get; private set; }
    [field: SerializeField]
    public ScrollRect ScrollRect { get; private set; }
    [field: SerializeField]
    public RectTransform InputAreaRoot { get; private set; }
    [field: SerializeField]
    public ConsoleDragAndTapHandler EnterChatButton { get; private set; }
    [field: SerializeField]
    public SendMessageControl MessageController { get; private set; }

    [SerializeField]
    private UnityEngine.UI.Text consoleLinePrefab;
    [SerializeField]
    private Color systemMessageColor;
    [SerializeField]
    private Color warningColor = Color.red;
    [SerializeField]
    private Color chatMessageColor;
    [SerializeField]
    private Color chatMessageDefaultNameColor;
    [SerializeField]
    protected Color sayColor;
    [SerializeField]
    private Color friendNameColor;
    private readonly Queue<UnityEngine.UI.Text> lines = new Queue<UnityEngine.UI.Text>();
    private const int MaxLineCount = 50;
    private bool promptRegisterForChat = true;
    protected bool chatLocked;
    private const bool HideChat = true;

    protected ChatControllerBase() { }

    private void Awake() { }
    protected virtual void DoAwake() { }
    private void Start() { }
    protected virtual void DoStart() { }
    protected virtual void UpdateLockedState() { }
    protected virtual void AddLine(string text) { }
    private UnityEngine.UI.Text ReuseLine() { return default; }
    private UnityEngine.UI.Text InstantiateNewLine() { return default; }
    protected void ReceiveMessage(MVGameMsgType msgType, Dictionary<object, object> message) { }
    private void AddAdminMessage(Dictionary<object, object> data) { }
    private void AddWarningMessage(Dictionary<object, object> data) { }
    private void HandleTeamChatMessage(Dictionary<object, object> data) { }
    private string FormatSayChatMessage(Dictionary<object, object> data) { return default; }
    private void AddChatLine(Dictionary<object, object> data) { }
    private string FormatTeamChatMessage(Dictionary<object, object> data) { return default; }
    private void HandleSayChatMessage(Dictionary<object, object> data) { }

    protected void OnSayChatMessageHeard(Dictionary<object, object> data)
    {
        AddLine(FormatSayChatMessage(data));
    }

    private void OnDestroy() { }

    protected void PromptRegisterForChatIfApplicable()
    {
        if (promptRegisterForChat && chatLocked)
        {
            promptRegisterForChat = false;
            if (MVGameControllerBase.IsTouristSession)
            {
                NotificationController.PushNotification(NotificationType.RegisterToChat);
            }
        }
    }
}
