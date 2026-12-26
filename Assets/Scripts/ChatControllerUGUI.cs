using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChatControllerUGUI : ChatControllerBase
{
    [SerializeField]
    private RectTransform inputAreaDeactivated;
    [SerializeField]
    private InputField inputField;
    [SerializeField]
    private CanvasGroup canvasGroup;
    [SerializeField]
    private Color killMessageColor;
    [SerializeField]
    private VerticalLayoutGroup textGroup;
    private bool waitForLocalPlayerReady;
    private bool shouldUpdateFade;
    private float startTime;
    private const float TimeBeforeFade = 10f;
    private const float FadeTime = 1f;
    private float currFade;
    private bool currentlyInLobbyState;

    public ChatControllerUGUI() { }

    protected override void DoAwake()
    {
        inputAreaDeactivated.gameObject.SetActive(value: true);
        startTime = Time.time;
    }

    protected override void DoStart()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyRegister x, BaseEventData y) =>
        {
            x.RegisterShortcutKey(KogamaControls.ShowChat, KeyState.Down, ChatHotkeyPressed);
        });
        SendMessageControl messageController = base.MessageController;
        messageController.DoSend = (UnityAction<bool>)Delegate.Combine(messageController.DoSend, new UnityAction<bool>(ChatFocusChanged));
        SendMessageControl messageController2 = base.MessageController;
        messageController2.SpamWarning = (UnityAction)Delegate.Combine(messageController2.SpamWarning, new UnityAction(WarnForSpam));
        base.MessageController.InitializeToSayChat(sayChatVisible: false);
        base.ScrollRect.onValueChanged.AddListener(ScrollbarChanged);
        if (TouchControls.Available)
        {
            foreach (Graphic graphic in inputField.GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = false;
            }
        }
    }

    public bool CanWrite => !chatLocked && !waitForLocalPlayerReady;

    public Rect WritingArea()
    {
        if (!inputField.isActiveAndEnabled || canvasGroup.alpha < 0.1f)
        {
            return Rect.zero;
        }
        Canvas canvas = inputField.GetComponentInParent<Canvas>().rootCanvas;
        Camera view = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector3[] corners = new Vector3[4];
        ((RectTransform)inputField.transform).GetWorldCorners(corners);
        Vector2 from = RectTransformUtility.WorldToScreenPoint(view, corners[0]);
        return new Rect(from, RectTransformUtility.WorldToScreenPoint(view, corners[2]) - from);
    }

    public void SubscribeToMessages()
    {
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Combine(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(ReceiveMessage));
    }

    private void WarnForSpam()
    {
        AddLine(TM._("Warning: You are sending too many messages, please wait a few moments before sending again."));
    }

    public void Initialize()
    {
        waitForLocalPlayerReady = true;
        if (MVGameControllerBase.Game.LocalPlayer.IsReady)
        {
            InitializeReady();
        }
    }

    private void InitializeReady()
    {
        waitForLocalPlayerReady = false;
        transform.SetAsLastSibling();
        ChatFocusChanged(MVGameControllerBase.GameMode != MVGameMode.Edit && MVGameControllerBase.GameMode != MVGameMode.SpaceEdit);
        if (MVGameControllerBase.GameMode == MVGameMode.Play || MVGameControllerBase.GameMode == MVGameMode.SpacePlay)
        {
            shouldUpdateFade = false;
            if (!TouchControls.Available)
            {
                inputField.ActivateInputField();
            }
        }
        UpdateLockedState();
        currentlyInLobbyState = true;
        if (MVGameControllerBase.GameMode == MVGameMode.Edit)
        {
            inputField.DeactivateInputField();
            base.MessageController.OnInputFocusChange(isFocused: false);
        }
        SayChatBubbleVisibilityManager.OnSayChatMessageHeard = (Action<Dictionary<object, object>>)Delegate.Combine(SayChatBubbleVisibilityManager.OnSayChatMessageHeard, new Action<Dictionary<object, object>>(base.OnSayChatMessageHeard));
    }

    protected override void UpdateLockedState()
    {
        base.UpdateLockedState();
        inputAreaDeactivated.gameObject.SetActive(chatLocked);
    }

    private void Update()
    {
        if (waitForLocalPlayerReady)
        {
            MVLocalPlayer localPlayer = MVGameControllerBase.Game.LocalPlayer;
            if (localPlayer.IsReady || (localPlayer.IsAdmin && localPlayer.PlayerState == PlayerGameState.Observer))
            {
                InitializeReady();
            }
            return;
        }
        if (inputField.isFocused)
        {
            UpdateFadeTime();
        }
        if (shouldUpdateFade && Time.time - startTime >= 10f)
        {
            currFade += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, currFade);
            if (currFade >= 1f)
            {
                shouldUpdateFade = false;
                canvasGroup.blocksRaycasts = false;
            }
        }
    }

    private void ChatHotkeyPressed()
    {
        if (!inputField.isFocused && !TouchControls.Available)
        {
            PromptRegisterForChatIfApplicable();
            ChatFocusChanged(enterChatMode: true);
            inputField.ActivateInputField();
        }
    }

    public void ChatFocusChanged(bool enterChatMode)
    {
        if (enterChatMode)
        {
            base.InputAreaRoot.gameObject.SetActive(!chatLocked);
            inputAreaDeactivated.gameObject.SetActive(chatLocked);
            if (!TouchControls.Available)
            {
                inputField.ActivateInputField();
            }
            base.MessageController.OnInputFocusChange(isFocused: true);
        }
        else
        {
            bool flag = MVGameControllerBase.EditModeUI != null && !MVGameControllerBase.EditModeUI.IsInPlayInEditMode;
            base.MessageController.OnInputFocusChange(isFocused: false);
            if (!currentlyInLobbyState || flag)
            {
                inputField.DeactivateInputField();
                inputAreaDeactivated.gameObject.SetActive(!flag);
                base.InputAreaRoot.gameObject.SetActive(flag);
            }
        }
        shouldUpdateFade = true;
        UpdateFadeTime();
        if (MVGameControllerBase.GameMode == MVGameMode.Play || MVGameControllerBase.GameMode == MVGameMode.SpacePlay)
        {
            shouldUpdateFade = !currentlyInLobbyState;
        }
    }

    public void UpdateFadeTime()
    {
        if (MVGameControllerBase.JoinState == MVJoinState.Playing)
        {
            canvasGroup.alpha = 1f;
            currFade = 0f;
            startTime = Time.time;
            canvasGroup.blocksRaycasts = true;
        }
    }

    private void ScrollbarChanged(Vector2 value)
    {
        shouldUpdateFade = true;
        if (MVGameControllerBase.GameMode == MVGameMode.Play || MVGameControllerBase.GameMode == MVGameMode.SpacePlay)
        {
            shouldUpdateFade = !currentlyInLobbyState;
        }
        UpdateFadeTime();
    }

    public void OnInGameMenuStateChange(bool cursorLocked)
    {
        currentlyInLobbyState = !cursorLocked;
        UpdateFadeTime();
        shouldUpdateFade = cursorLocked;
        ChatFocusChanged(enterChatMode: false);
        bool flag = !MVGameControllerBase.LocalPlayer.IsChatLocked && !cursorLocked;
        base.InputAreaRoot.gameObject.SetActive(flag);
        inputAreaDeactivated.gameObject.SetActive(!flag);
        base.ScrollRect.verticalNormalizedPosition = 0f;
    }

    protected override void AddLine(string text)
    {
        base.AddLine(text);
        if (base.ScrollRect.verticalNormalizedPosition != 0f)
        {
            textGroup.gameObject.SetActive(value: false);
            textGroup.gameObject.SetActive(value: true);
        }
        UpdateFadeTime();
        if (MVGameControllerBase.GameMode == MVGameMode.Play || MVGameControllerBase.GameMode == MVGameMode.SpacePlay)
        {
            shouldUpdateFade = !currentlyInLobbyState;
        }
    }

    private void OnEnable()
    {
        shouldUpdateFade = true;
        UpdateFadeTime();
    }
}
