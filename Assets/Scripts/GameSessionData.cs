using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using MV.Common;
using UnityEngine.Scripting;

public class GameSessionData
{
    public const string DataServerIP = "serverIP";
    public const string DataProfileID = "profileID";
    public const string DataPlanetID = "planetID";
    public const string DataGameMode = "gameMode";
    public const string DataLanguage = "language";
    public const string DataEmbedded = "embedded";
    public const string DataEmbeddedSite = "embeddedSite";
    public const string DataToken = "token";
    public const string DataSessionToken = "sessionToken";
    public const string DataPlayButtonAdsEnabledDefault = "playButtonAdsEnabledDefault";
    public const string DataBoostersEnabledDefault = "boostersEnabledDefault";
    public const string DataInterstitialsAdsEnabledDefault = "interstitialsAdsEnabledDefault";
    public const string DataRewardedAdsEnabledDefault = "rewardedAdsEnabledDefault";
    public const string DataSessionID = "newPlanetName";
    public const string DataPlanetName = "planetName";
    public const string DataPlanetImageURL = "planetImageURL";
    public string serverIP = string.Empty;
    public int profileID = -1;
    public int planetID = -1;
    public MVGameMode gameMode = MVGameMode.Play;
    public string language = string.Empty;
    public bool embedded;
    public string embeddedSite;
    public string token = string.Empty;
    public string sessionToken;
    public string newPlanetName = "game-server-test";
    public string planetName;
    public string planetImageURL;
    public string pingURL = string.Empty;
    public string disconnectURL = string.Empty;
    public string gameRewardURL = string.Empty;
    public string gamePublishedURL = string.Empty;
    public string purchaseGoldURL = string.Empty;
    public string loginURL = string.Empty;
    public string signupURL = string.Empty;
    public string idleURL = string.Empty;
    public string disconnectedURL = string.Empty;
    public string playerProfileURL = string.Empty;
    public string eliteUpgradeURL = string.Empty;
    public string region = "RegionNotDefined";
    public string ezKey = "h5g9REtmi1LT7JY5";
    public string reauthURL = string.Empty;
    public string gameRewardDataURL = string.Empty;
    public string referrer = string.Empty;
    public bool detailedStats;
    public bool playButtonAdsEnabledDefault;
    public bool boostersEnabledDefault;
    public bool interstitialsAdsEnabledDefault;
    public bool rewardedAdsEnabledDefault;

    public ConnectionProtocol ConnectionProtocol => ConnectionProtocol.Udp;

    public GameSessionData()
    {
    }

    public GameSessionData(Dictionary<string, object> gameSessionData)
    {
        serverIP = (string)gameSessionData["serverIP"];
        profileID = (int)gameSessionData["profileID"];
        planetID = (int)gameSessionData["planetID"];
        gameMode = (MVGameMode)gameSessionData["gameMode"];
        language = (string)gameSessionData["language"];
        embedded = (bool)gameSessionData["embedded"];
        token = (string)gameSessionData["token"];
        if (gameSessionData.ContainsKey("newToken"))
        {
            newToken = (string)gameSessionData["newToken"];
        }
        if (gameSessionData.ContainsKey("newPlanetName"))
        {
            newPlanetName = (string)gameSessionData["newPlanetName"];
        }
        if (gameMode == MVGameMode.CharacterEditor)
        {
            planetID = -1;
        }
    }

    public bool GetIsRedirectAllowed()
    {
        return true;
    }

    public override string ToString()
    {
        return $"serverIP {serverIP}. profileID {profileID}. planetID {planetID}. gameMode {gameMode}. language {language}. embedded {embedded}. token {token}. newToken {newToken}. newPlanetName {newPlanetName}.";
    }
}
