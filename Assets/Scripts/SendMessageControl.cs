using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Assets.Scripts.AdIntegration;
using Assets.Scripts.AdIntegration.Web;
using BuildSystem;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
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
    private float intervalForMessages = 5f;
    [SerializeField]
    private int maxMessagesPerInterval = 5;
    private Regex whiteSpaceCheck;
    private int frameCountSent;
    private const float sendMessageDelay = 0.01f;
    private float sendMessageCooldownTime;
    private List<float> spamList = new List<float>();
    private MVGameMsgType selectedChat = MVGameMsgType.Chat;
    private bool isSayChatIconVisible;
    private Color sayChatColor;
    private List<byte> oomBytes = new List<byte>();
    private int bytesPerFrame = 1048576;

    public Color SayChatColor
    {
        set
        {
            sayChatColor = value;
        }
    }

    public SendMessageControl() { }

    private void Awake()
    {
        whiteSpaceCheck = new Regex("\\S");
        MVTeamManager teamManager = MVGameControllerBase.Game.TeamManager;
        teamManager.OnTeamsUpdated = (MVTeamManager.OnTeamsUpdatedDelegate)Delegate.Combine(teamManager.OnTeamsUpdated, new MVTeamManager.OnTeamsUpdatedDelegate(ChangeTeamChatColor));
        MVPlayerContainer mVPlayerContainer = MVGameControllerBase.Game.MVPlayerContainer;
        mVPlayerContainer.OnPlayerListChanged = (Action)Delegate.Combine(mVPlayerContainer.OnPlayerListChanged, new Action(ChangeTeamChatColor));
    }

    public void InitializeToSayChat(bool sayChatVisible)
    {
        ActivateSayChat(sayChatVisible);
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive && MVGameControllerBase.Game != null)
        {
            MVTeamManager teamManager = MVGameControllerBase.Game.TeamManager;
            teamManager.OnTeamsUpdated = (MVTeamManager.OnTeamsUpdatedDelegate)Delegate.Remove(teamManager.OnTeamsUpdated, new MVTeamManager.OnTeamsUpdatedDelegate(ChangeTeamChatColor));
            MVPlayerContainer mVPlayerContainer = MVGameControllerBase.Game.MVPlayerContainer;
            mVPlayerContainer.OnPlayerListChanged = (Action)Delegate.Remove(mVPlayerContainer.OnPlayerListChanged, new Action(ChangeTeamChatColor));
        }
    }

    private void Send()
    {
        if (sendMessageCooldownTime > Time.time)
        {
            EnforceCharacterLimit();
            return;
        }
        sendMessageCooldownTime = Time.time + 0.01f;
        string text = inputField.text;
        text = Regex.Replace(text, "\\r\\n?|\\n", string.Empty);
        SanitizeMessage(ref text, "size");
        inputField.text = string.Empty;
        if (whiteSpaceCheck.Match(text).Length <= 0)
        {
            if (DoSend != null)
            {
                DoSend(arg0: false);
            }
            return;
        }
        for (int i = 0; i < spamList.Count; i++)
        {
            if (Time.timeSinceLevelLoad - spamList[i] > intervalForMessages)
            {
                spamList.Remove(spamList[i]);
            }
        }
        if (spamList.Count > maxMessagesPerInterval)
        {
            if (SpamWarning != null)
            {
                SpamWarning();
            }
        }
        else
        {
            spamList.Add(Time.timeSinceLevelLoad);
            SendChatMessage(text);
        }
    }

    public void Submit(string text)
    {
        inputField.text = text;
        Send();
    }

    public void OnInputFieldChange()
    {
        string text = inputField.text;
        if (text != string.Empty && text.Substring(text.Length - 1, 1) == " " && HandleChatSwapCommand(text.Substring(0, text.Length - 1)))
        {
            return;
        }
        if (text.IndexOf("\n") >= 0)
        {
            frameCountSent = Time.frameCount;
            Send();
            return;
        }
        if (text.IndexOf("\t") >= 0)
        {
            text = text.Substring(0, text.Length - 1);
            inputField.text = text;
            SetToNextChat();
            return;
        }
        EnforceCharacterLimit();
        if (selectedChat == MVGameMsgType.SayChat && !isSayChatIconVisible)
        {
            SetSayChatBubbleVisible(visible: true);
        }
        else if (selectedChat != MVGameMsgType.SayChat && isSayChatIconVisible)
        {
            SetSayChatBubbleVisible(visible: false);
        }
        if (frameCountSent == Time.frameCount)
        {
            inputField.text = string.Empty;
        }
    }

    private void EnforceCharacterLimit()
    {
        string text = inputField.text;
        if (text.Length >= inputField.characterLimit)
        {
            text = text.Substring(0, inputField.characterLimit - 1);
            inputField.text = text;
        }
    }

    private void SendChatMessage(string chatMsg)
    {
        if (chatMsg == string.Empty)
        {
            return;
        }
        if (chatMsg.Length > 256)
        {
            chatMsg = chatMsg.Substring(0, 256);
        }
        if (HandleChatSwapCommand(chatMsg))
        {
            return;
        }
        if (HandleChatCommands(chatMsg))
        {
            if (selectedChat == MVGameMsgType.SayChat)
            {
                SetSayChatBubbleVisible(visible: false);
            }
            MVGameControllerBase.OperationRequests.PostChatMsg(new Dictionary<object, object>
            {
                {
                    (byte)0,
                    MVGameControllerBase.Game.LocalPlayer.ActorNr
                },
                {
                    (byte)5,
                    chatMsg
                }
            }, selectedChat);
        }
        if (DoSend != null)
        {
            DoSend(arg0: false);
        }
    }

    private bool HandleChatCommands(string chatMsg)
    {
        bool result = false;
        if (chatMsg == "/h")
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, CreateHelpTxt());
        }
        else if (chatMsg == "/f")
        {
            ExecuteEvents.ExecuteHierarchy(base.gameObject, null, (IToggleFps x, BaseEventData y) =>
            {
                x.ToggleFps();
            });
        }
        else if (chatMsg == "/r")
        {
            Vector2 originalSize = ScreenSizeOptimizer.originalSize;
            if (originalSize.magnitude == 0f)
            {
                originalSize = new Vector2(Screen.width, Screen.height);
            }
            float magnitude = originalSize.magnitude;
            float num = ((Screen.dpi > 0f) ? Screen.dpi : 96f);
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("Current Resolution: {0} x {1} y\nOriginal Resolution: {2}\nDPI: {3}", Screen.width, Screen.height, originalSize, Screen.dpi));
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("Physical Size: {0} inches\nPlaying on touch device in WebGL: {1}", magnitude / num, MVGameControllerBase.WebPlayAsTouch));
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("Playing on half resolution: {0}", ScreenSizeOptimizer.IsInHalfResolution));
        }
        else if (chatMsg == "/m")
        {
            Vector3 one = Vector3.one;
            Quaternion identity = Quaternion.identity;
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "Math validation test");
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "Vector3.one " + MathFunctions.IsVectorFloatsValid(one));
            one.x = float.PositiveInfinity;
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "vector3.x = float.PositiveInfinity " + MathFunctions.IsVectorFloatsValid(one));
            one.x = float.NaN;
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "vector3.x = float.NaN " + MathFunctions.IsVectorFloatsValid(one));
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "Quaternion.identity " + MathFunctions.IsQuaternionFloatsValid(identity));
            identity.x = float.PositiveInfinity;
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "q.x = float.PositiveInfinity " + MathFunctions.IsQuaternionFloatsValid(identity));
            identity.x = float.NaN;
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "q.x = float.NaN " + MathFunctions.IsQuaternionFloatsValid(identity));
        }
        else if (chatMsg == "/c")
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, CreateChatCommandsHelpTxt());
        }
        else if (chatMsg == "/hd")
        {
            NotificationController.ToggleHDIsDeprecated();
        }
        else if (chatMsg == "/ru")
        {
            Debug.Log("Remote Playmode Avatar should remove his UI. Build mode avatar should do the same and also unequip the edit mode cube.");
            Debug.LogError("Build and play mode UI not implemented yet.");
            ChatCommandManager.ChatCommandActivated(ChatCommand.HideAllUI);
        }
        else if (chatMsg == "/gp")
        {
            GamePassesManager.ShowGamePassDataInConsole = !GamePassesManager.ShowGamePassDataInConsole;
        }
        else if (chatMsg == "/rgp")
        {
            MVGameControllerBase.Game.OperationRequestSender.ResetPlayerPlanetData();
        }
        else if (chatMsg == "/dt")
        {
            bool flag = GamePassesManager.PlayerPlanetData.playerPlanetMetaData.DailyWelcomeRewardClaimedToday();
            Debug.Log("resultDailyWelcomeRewardClaimedToday " + flag);
            DateTime utcNow = DateTime.UtcNow;
            DateTime lastDailyWelcomeRewardClaim = GamePassesManager.PlayerPlanetData.playerPlanetMetaData.lastDailyWelcomeRewardClaim;
            Debug.Log("utcNow " + utcNow);
            Debug.Log("GamePassesManager.PlayerPlanetData.playerPlanetMetaData.lastDailyWelcomeRewardClaim " + GamePassesManager.PlayerPlanetData.playerPlanetMetaData.lastDailyWelcomeRewardClaim);
            Debug.Log("lastDailyWelcomeRewardClaim.DayOfYear " + lastDailyWelcomeRewardClaim.DayOfYear);
            Debug.Log("utcNow.DayOfYear " + utcNow.DayOfYear);
            Debug.Log("resultDebug " + (lastDailyWelcomeRewardClaim.DayOfYear == utcNow.DayOfYear && lastDailyWelcomeRewardClaim.Year == utcNow.Year));
        }
        else if (chatMsg == "/ter")
        {
            Debug.Log("Testing context. chat msg test error.");
            Debug.LogError("chat msg test error");
        }
        else if (chatMsg == "/tex")
        {
            Debug.Log("Testing context. chat msg test ex.");
            throw new Exception("chat msg test ex");
        }
        else if (chatMsg == "/sat")
        {
            return false;
        }
        else if (chatMsg == "/shaderInfo")
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format(TM._("Shader: {0}\nAniso level: {1}\nFilter mode: {2}"), MVGameControllerBase.MaterialLoader.CubeModelMaterial.shader.name, MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.anisoLevel, MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.filterMode));
        }
        else if (chatMsg == "/materialInfo")
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, MVGameControllerBase.MaterialLoader.MaterialLoaderInfo());
        }
        else if (chatMsg == "/build")
        {
            ShowBuildInformation();
        }
        else if (chatMsg == "/region")
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format(TM._("Region: {0}"), MVGameControllerBase.Game.Region));
        }
        else if (chatMsg.StartsWith("/convertSingle"))
        {
            string text = chatMsg.Substring(14).Trim();
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "Vector3FromSerialize: [" + text + "]");
            Vector3 vector = text.ToVector3FromSerializeString();
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "Vector3FromSerialize result: [" + vector.ToString() + "]");
        }
        else if (chatMsg == "/no")
        {
            ChatCommandManager.ChatCommandActivated(ChatCommand.StartShake);
        }
        else if (chatMsg == "/yes")
        {
            ChatCommandManager.ChatCommandActivated(ChatCommand.StartNod);
        }
        else if (chatMsg == "/wave")
        {
            ChatCommandManager.ChatCommandActivated(ChatCommand.StartWave);
        }
        else if (chatMsg == "/ad")
        {
            if (MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest)
            {
                MVGameControllerBase.AdManager.RequestInterstitial(OnAdShownCallback, AdContext.None);
            }
        }
        else if (chatMsg == "/url")
        {
            Debug.LogError("Testing: Redirect allowed: " + MVGameControllerBase.GameSessionData.GetIsRedirectAllowed());
        }
        else if (chatMsg == "/iad")
        {
            MVGameControllerBase.AdManager.RequestInterstitial(OnAdShownCallback, AdContext.None);
        }
        else if (chatMsg == "/rad")
        {
            MVGameControllerBase.AdManager.RequestRewardedAd(OnAdShownCallback, AdContext.None);
        }
        else if (chatMsg == "/adtest")
        {
            (MVGameControllerBase.AdManager as WebAdManager)?.CreateAdManagerHack();
        }
        else if (chatMsg == "/admanager")
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "AdManager: [" + MVGameControllerBase.AdManager.GetType() + "]");
            WebAdManager webAdManager = MVGameControllerBase.AdManager as WebAdManager;
            if (webAdManager != null)
            {
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("EmbeddedSiteSDKAvailable: [{0}]", webAdManager.EmbeddedSiteSDKAvailable));
                EmbeddedSiteConfigData embeddedSiteConfig = webAdManager.EmbeddedSiteConfig;
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("SiteEnum: [{0}]", embeddedSiteConfig.siteEnum));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("showTouristPromotion: [{0}]", embeddedSiteConfig.showTouristPromotion));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("allowsOpenInNewTab: [{0}]", embeddedSiteConfig.allowsOpenInNewTab));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("allowsRedirectToWebpage: [{0}]", embeddedSiteConfig.allowsRedirectToWebpage));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("allowsModals: [{0}]", embeddedSiteConfig.allowsModals));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("integratedSdk: [{0}]", embeddedSiteConfig.integratedSdk));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("allowsFallbackAds: [{0}]", embeddedSiteConfig.allowsFallbackAds));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("showPlayButtonAd: [{0}]", embeddedSiteConfig.showPlayButtonAd));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("hideGoldShop: [{0}]", embeddedSiteConfig.hideGoldShop));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("allowInHouseAds: [{0}]", embeddedSiteConfig.allowInHouseAds));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("removeFullscreenButton: [{0}]", embeddedSiteConfig.removeFullscreenButton));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("hideSignUp: [{0}]", embeddedSiteConfig.hideSignUp));
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("noPlayButtonVideoIcon: [{0}]", embeddedSiteConfig.noPlayButtonVideoIcon));
                foreach (string item in embeddedSiteConfig.sites)
                {
                    MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, "Site [" + item + "]");
                }
            }
            else
            {
                AdSDKManager adSDKManager = MVGameControllerBase.AdManager as AdSDKManager;
                if (adSDKManager != null)
                {
                    MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("WasInitializedSuccessfully: [{0}]", adSDKManager.WasInitializedSuccessfully));
                    MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, string.Format("AdSDK: [{0}]", adSDKManager.AdSDKType));
                }
            }
        }
        else if (chatMsg == "/gdforce")
        {
            EmbeddedSiteConfigData site3 = new EmbeddedSiteConfigData
            {
                integratedSdk = true,
                siteEnum = EmbeddedSite.GameDistribution
            };
            (MVGameControllerBase.AdManager as WebAdManager)?.ForceCreateEmbeddedSiteSDK(site3);
        }
        else if (chatMsg == "/embedforce")
        {
            EmbeddedSiteConfigData site2 = new EmbeddedSiteConfigData
            {
                integratedSdk = false,
                siteEnum = EmbeddedSite.DefaultEmbedded,
                showTouristPromotion = true,
                allowsOpenInNewTab = true,
                allowsRedirectToWebpage = true,
                allowsModals = true,
                allowsFallbackAds = true,
                showPlayButtonAd = true
            };
            (MVGameControllerBase.AdManager as WebAdManager)?.ForceCreateEmbeddedSiteSDK(site2);
        }
        else if (chatMsg == "/pokiforce")
        {
            EmbeddedSiteConfigData site = new EmbeddedSiteConfigData
            {
                integratedSdk = true,
                siteEnum = EmbeddedSite.Poki
            };
            (MVGameControllerBase.AdManager as WebAdManager)?.ForceCreateEmbeddedSiteSDK(site);
        }
        else if (chatMsg == "/export")
        {
            ObjExportHandler.InitializePicking();
        }
        else if (chatMsg == "/exportself")
        {
            ObjExportHandler.ExportSelfAvatar();
        }
        else if (chatMsg[0] == '/')
        {
            TextCommand.Resolve(chatMsg);
        }
        else
        {
            result = true;
        }
        return result;
    }

    private IEnumerator OOMTest()
    {
        while (!MVGameControllerBase.Quitting)
        {
            byte[] newBytes = new byte[bytesPerFrame];
            oomBytes.AddRange(newBytes);
            yield return null;
        }
    }

    private void OnAdShownCallback(InterstitialAdResult interstitialResult)
    {
        Debug.Log("WebGL Ad shown: " + interstitialResult);
    }

    private void OnAdShownCallback(RewardedAdResult result)
    {
        Debug.Log("WebGL Ad shown: " + result);
    }

    private static void ShowBuildInformation()
    {
        string message = string.Format(TM._("Version: {0}\nBranch: {1}"), GameBuildSettings.VersionString, GameBuildSettings.BranchName);
        MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, message);
    }

    public static string CreateHelpTxt()
    {
        string text = "\n";
        if (!MVGameControllerBase.IsTouristSession)
        {
            text += TM._("\nType: /c to see available chat commands.\n\n");
        }
        if (MVGameControllerBase.WebPlayAsTouch)
        {
            return text;
        }
        MVGameMode mVGameMode = MVGameControllerBase.GameMode;
        if (MVGameControllerBase.IsPlaying)
        {
            mVGameMode = MVGameMode.Play;
        }
        switch (mVGameMode)
        {
        case MVGameMode.CharacterEditor:
            return string.Empty;
        case MVGameMode.Edit:
        case MVGameMode.SpaceEdit:
            text += TM._("\n<Right mouse> Hold to look\n<WASD> Move\n<Scroll wheel> Move up and down\n<Shift> Hold to move fast\n");
            break;
        case MVGameMode.Play:
        case MVGameMode.SpacePlay:
            text += TM._("<M> Menu");
            text += TM._("\n<H> Toggle HD Mode\n<WASD> Move\n<Space> Jump\n<K> Respawn\n<Left Mouse> Fire Weapon\n<Q> Holster equipped weapon\n<V> Drop equipped weapon");
            break;
        }
        return text;
    }

    public static string CreateChatCommandsHelpTxt()
    {
        string empty = string.Empty;
        empty += "\nType: /yes to nod your head.";
        empty += "\nType: /no to shake your head.";
        empty += "\nType: /wave to wave your arms.";
        empty += "\n\nType: /all to enter all chat. ";
        empty += "\nType: /team to enter team chat.";
        return empty + "\nType: /say to enter say chat.";
    }

    private static void SanitizeMessage(ref string message, string tagToSanitize)
    {
        bool flag = false;
        char[] array = message.ToLower().ToCharArray();
        int num = 0;
        int num2 = 0;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == '<' && !flag)
            {
                num = i;
                flag = true;
            }
            else if ((array[i] == '>' || i == array.Length - 1) && flag)
            {
                num2 = i + 1;
                flag = false;
                string text = new string(array, num, num2 - num);
                if (text.Contains(tagToSanitize))
                {
                    message = message.Remove(num, num2 - num);
                    array = message.ToLower().ToCharArray();
                    i -= num2 - num;
                }
            }
        }
    }

    private bool HandleChatSwapCommand(string message)
    {
        bool result = true;
        if (message.Equals("/all", StringComparison.OrdinalIgnoreCase))
        {
            SwapChat(MVGameMsgType.Chat);
            message = string.Empty;
            inputField.text = message;
        }
        else if (message.Equals("/team", StringComparison.OrdinalIgnoreCase))
        {
            SwapChat(MVGameMsgType.TeamChat);
            message = string.Empty;
            inputField.text = message;
        }
        else if (message.Equals("/say", StringComparison.OrdinalIgnoreCase))
        {
            SwapChat(MVGameMsgType.SayChat);
            message = string.Empty;
            inputField.text = message;
        }
        else
        {
            result = false;
        }
        return result;
    }

    private void SwapChat(MVGameMsgType newChat)
    {
        switch (newChat)
        {
        case MVGameMsgType.Chat:
            ActivateAllChat();
            break;
        case MVGameMsgType.TeamChat:
            ActivateTeamChat();
            break;
        case MVGameMsgType.SayChat:
            ActivateSayChat(sayChatVisible: true);
            break;
        }
    }

    private void ActivateAllChat()
    {
        if (selectedChat == MVGameMsgType.SayChat)
        {
            SetSayChatBubbleVisible(visible: false);
        }
        currentChat.text = "[ All ]";
        currentChat.color = Color.white;
        selectedChat = MVGameMsgType.Chat;
    }

    private void ActivateTeamChat()
    {
        if (MVGameControllerBase.Game.TeamManager.TeamCount() >= 2)
        {
            if (selectedChat == MVGameMsgType.SayChat)
            {
                SetSayChatBubbleVisible(visible: false);
            }
            currentChat.text = "[ Team ]";
            selectedChat = MVGameMsgType.TeamChat;
            ChangeTeamChatColor();
        }
    }

    private void ActivateSayChat(bool sayChatVisible)
    {
        if (selectedChat != MVGameMsgType.SayChat && sayChatVisible)
        {
            SetSayChatBubbleVisible(visible: true);
        }
        currentChat.text = "[ Say ]";
        currentChat.color = sayChatColor;
        selectedChat = MVGameMsgType.SayChat;
    }

    private void ChangeTeamChatColor()
    {
        if (selectedChat == MVGameMsgType.TeamChat)
        {
            currentChat.color = Styles.GetTeamColor(MVGameControllerBase.LocalPlayer.Team);
        }
    }

    public void SetToNextChat()
    {
        MVGameMsgType nextChat = GetNextChat();
        SwapChat(nextChat);
    }

    private MVGameMsgType GetNextChat()
    {
        MVGameMsgType mVGameMsgType = selectedChat;
        mVGameMsgType++;
        if (mVGameMsgType > MVGameMsgType.SayChat)
        {
            mVGameMsgType = MVGameMsgType.Chat;
        }
        if (mVGameMsgType == MVGameMsgType.TeamChat && MVGameControllerBase.Game.TeamManager.TeamCount() < 2)
        {
            mVGameMsgType = MVGameMsgType.SayChat;
        }
        return mVGameMsgType;
    }

    public void OnInputFocusChange(bool isFocused)
    {
        SetSayChatBubbleVisibleIfActive(isFocused);
    }

    private void SetSayChatBubbleVisibleIfActive(bool visible)
    {
        if (selectedChat == MVGameMsgType.SayChat)
        {
            SetSayChatBubbleVisible(visible);
        }
    }

    private void SetSayChatBubbleVisible(bool visible)
    {
        if (!MVGameControllerBase.IsTouristSession)
        {
            MVGameControllerBase.OperationRequests.SetSayChatBubbleVisible(visible);
            isSayChatIconVisible = visible;
        }
    }
}
