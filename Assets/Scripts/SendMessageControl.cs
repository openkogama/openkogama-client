using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Assets.Scripts.AdIntegration;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SendMessageControl : MonoBehaviour
{
    public UnityAction<bool> DoSend;
    public UnityAction SpamWarning;
    private const string showPerGameData = "/gp";
    private const string resetPlayerPlanetData = "/rgp";
    private const string helpString = "/h";
    private const string fps = "/f";
    private const string resolution = "/r";
    private const string mathTest = "/m";
    private const string chatCommands = "/c";
    private const string removeUI = "/ru";
    private const string switchAvatarTest = "/sat";
    private const string oomTest = "/oom";
    private const string urlTest = "/url";
    private const string testError = "/ter";
    private const string testException = "/tex";
    private const string testDateTime = "/dt";
    private const string enableHD = "/hd";
    private const string buildInformation = "/build";
    private const string exportTool = "/export";
    private const string exportSelfTool = "/exportself";
    private const string chatChangeCommandAll = "/all";
    private const string chatChangeCommandTeam = "/team";
    private const string chatChangeCommandSay = "/say";
    private const string allChat = "[ All ]";
    private const string teamChat = "[ Team ]";
    private const string sayChat = "[ Say ]";
    private const string startHeadShake = "/no";
    private const string startNod = "/yes";
    private const string startWave = "/wave";
    private const string fyberTestSuite = "/fyber";
    private const string showAd = "/ad";
    private const string PrintRegion = "/region";
    private const string MaterialLoaderInfo = "/materialInfo";
    private const string pause = "/pause";
    private const string resume = "/resume";
    [SerializeField]
    private UnityEngine.UI.Text currentChat;
    [SerializeField]
    private InputField inputField;
    [SerializeField]
    private float intervalForMessages;
    [SerializeField]
    private int maxMessagesPerInterval;
    private Regex whiteSpaceCheck;
    private int frameCountSent;
    private const float sendMessageDelay = 0.01f;
    private float sendMessageCooldownTime;
    private List<float> spamList;
    private MVGameMsgType selectedChat;
    private bool isSayChatIconVisible;
    private Color sayChatColor;
    private List<byte> oomBytes;
    private int bytesPerFrame;

    public Color SayChatColor { set { } }

    public SendMessageControl() { }

    private void Awake() { }
    public void InitializeToSayChat(bool sayChatVisible) { }
    private void OnDestroy() { }
    private void Send() { }
    public void OnInputFieldChange() { }
    private void EnforceCharacterLimit() { }
    private void SendChatMessage(string chatMsg) { }
    private bool HandleChatCommands(string chatMsg) { return default; }
    private IEnumerator OOMTest() { return default; }
    private void OnAdShownCallback(InterstitialAdResult interstitialResult) { }
    private void OnAdShownCallback(RewardedAdResult result) { }
    private static void ShowBuildInformation() { }
    public static string CreateHelpTxt() { return default; }
    public static string CreateChatCommandsHelpTxt() { return default; }
    private static void SanitizeMessage(ref string message, string tagToSanitize) { }
    private bool HandleChatSwapCommand(string message) { return default; }
    private void SwapChat(MVGameMsgType newChat) { }
    private void ActivateAllChat() { }
    private void ActivateTeamChat() { }
    private void ActivateSayChat(bool sayChatVisible) { }
    private void ChangeTeamChatColor() { }
    public void SetToNextChat() { }
    private MVGameMsgType GetNextChat() { return default; }
    public void OnInputFocusChange(bool isFocused) { }
    private void SetSayChatBubbleVisibleIfActive(bool visible) { }
    private void SetSayChatBubbleVisible(bool visible) { }
}
