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

    private void Awake()
    {
        chatLocked = MVGameControllerBase.LocalPlayer.IsChatLocked;
        if (chatLocked)
        {
            gameObject.SetActive(value: false);
            return;
        }
        InputAreaRoot.gameObject.SetActive(value: false);
        EnterChatButton.gameObject.SetActive(value: false);
        DoAwake();
    }

    protected virtual void DoAwake() { }

    private void Start()
    {
        MessageController.SayChatColor = sayColor;
        DoStart();
    }

    protected virtual void DoStart() { }

    protected virtual void UpdateLockedState()
    {
        InputAreaRoot.gameObject.SetActive(!chatLocked);
        EnterChatButton.gameObject.SetActive(!chatLocked);
    }

    protected virtual void AddLine(string text)
    {
        UnityEngine.UI.Text text2 = ((lines.Count >= 50) ? ReuseLine() : InstantiateNewLine());
        text2.text = text;
    }

    private UnityEngine.UI.Text ReuseLine()
    {
        UnityEngine.UI.Text text = lines.Dequeue();
        lines.Enqueue(text);
        text.transform.SetParent(ContentPanel, worldPositionStays: false);
        text.transform.SetAsLastSibling();
        return text;
    }

    private UnityEngine.UI.Text InstantiateNewLine()
    {
        UnityEngine.UI.Text text = UnityEngine.Object.Instantiate(consoleLinePrefab, ContentPanel, worldPositionStays: false);
        lines.Enqueue(text);
        return text;
    }

    protected void ReceiveMessage(MVGameMsgType msgType, Dictionary<object, object> message)
    {
        switch (msgType)
        {
        case MVGameMsgType.Chat:
            AddChatLine(message);
            break;
        case MVGameMsgType.TeamChat:
            HandleTeamChatMessage(message);
            break;
        case MVGameMsgType.SayChat:
            HandleSayChatMessage(message);
            break;
        case MVGameMsgType.AdminMsg:
            AddAdminMessage(message);
            break;
        case MVGameMsgType.Warning:
            AddWarningMessage(message);
            break;
        }
    }

    private void AddAdminMessage(Dictionary<object, object> data)
    {
        string arg = (string)data[(byte)5];
        arg = $"<color=#{Styles.ColorToHex(systemMessageColor)}>{arg}</color>";
        AddLine(arg);
    }

    private void AddWarningMessage(Dictionary<object, object> data)
    {
        string text = (string)data[(byte)5];
        if (text.Length > 1536)
        {
            text = text.Substring(0, 1536);
        }
        text = $"<color=#{Styles.ColorToHex(warningColor)}>{text}</color>";
        AddLine(text);
    }

    private void HandleTeamChatMessage(Dictionary<object, object> data)
    {
        int actorNr = (int)data[(byte)0];
        MVPlayer playerUnsafe = MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(actorNr);
        if (MVGameControllerBase.Game.LocalPlayer.IsOnSameTeam(playerUnsafe))
        {
            AddLine(FormatTeamChatMessage(data));
        }
    }

    private string FormatSayChatMessage(Dictionary<object, object> data)
    {
        string text = (string)data[(byte)5];
        int actorNumber = (int)data[(byte)0];
        string text2 = "(says)";
        Color teamColor = chatMessageDefaultNameColor;
        MVPlayer mVPlayer = MVGameControllerBase.Game.MVPlayerContainer[actorNumber];
        if (MVGameControllerBase.Game.TeamManager.TeamCount() > 1)
        {
            teamColor = Styles.GetTeamColor(mVPlayer.Team);
        }
        Color color = teamColor;
        if (MVGameControllerBase.Game.Friends.IsFriend(mVPlayer.ProfileID))
        {
            color = friendNameColor;
        }
        return $"<color=#{Styles.ColorToHex(color)}>[{mVPlayer.UserProfileData.UserName}] </color><color=#{Styles.ColorToHex(sayColor)}>{text2}: </color><color=#{Styles.ColorToHex(chatMessageColor)}>{text}</color>";
    }

    private void AddChatLine(Dictionary<object, object> data)
    {
        string text = (string)data[(byte)5];
        int actorNumber = (int)data[(byte)0];
        Color teamColor = chatMessageDefaultNameColor;
        MVPlayer mVPlayer = MVGameControllerBase.Game.MVPlayerContainer[actorNumber];
        if (MVGameControllerBase.Game.TeamManager.TeamCount() > 1)
        {
            teamColor = Styles.GetTeamColor(mVPlayer.Team);
        }
        bool flag = MVGameControllerBase.Game.Friends.IsFriend(mVPlayer.ProfileID);
        string format = "<color=#{0}>[{1}]: </color><color=#{2}>{3}</color>";
        if (flag)
        {
            format = "<color=#{0}>[{1}]: </color><color=#{2}>{3}</color>";
            teamColor = friendNameColor;
        }
        string text2 = string.Format(format, Styles.ColorToHex(teamColor), mVPlayer.UserProfileData.UserName, Styles.ColorToHex(chatMessageColor), text);
        AddLine(text2);
    }

    private string FormatTeamChatMessage(Dictionary<object, object> data)
    {
        string text = (string)data[(byte)5];
        int actorNumber = (int)data[(byte)0];
        string text2 = "(Team)";
        Color teamColor = chatMessageDefaultNameColor;
        MVPlayer mVPlayer = MVGameControllerBase.Game.MVPlayerContainer[actorNumber];
        if (MVGameControllerBase.Game.TeamManager.TeamCount() > 1)
        {
            teamColor = Styles.GetTeamColor(mVPlayer.Team);
        }
        Color color = teamColor;
        if (MVGameControllerBase.Game.Friends.IsFriend(mVPlayer.ProfileID))
        {
            color = friendNameColor;
        }
        return $"<color=#{Styles.ColorToHex(color)}>[{mVPlayer.UserProfileData.UserName}] </color><color=#{Styles.ColorToHex(teamColor)}>{text2}: </color><color=#{Styles.ColorToHex(chatMessageColor)}>{text}</color>";
    }

    private void HandleSayChatMessage(Dictionary<object, object> data)
    {
        int num = (int)data[(byte)0];
        if (MVGameControllerBase.Game.LocalPlayer.ActorNr == num)
        {
            OnSayChatMessageHeard(data);
        }
        if (MVGameControllerBase.Game.LocalPlayer.PlayerState == PlayerGameState.Normal && gameObject.activeInHierarchy && SayChatBubbleVisibilityManager.OnSayChatMessageRecieved != null)
        {
            SayChatBubbleVisibilityManager.OnSayChatMessageRecieved(num, data);
        }
    }

    protected void OnSayChatMessageHeard(Dictionary<object, object> data)
    {
        AddLine(FormatSayChatMessage(data));
    }

    private void OnDestroy()
    {
        SayChatBubbleVisibilityManager.OnSayChatMessageHeard = (Action<Dictionary<object, object>>)Delegate.Remove(SayChatBubbleVisibilityManager.OnSayChatMessageHeard, new Action<Dictionary<object, object>>(OnSayChatMessageHeard));
    }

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
