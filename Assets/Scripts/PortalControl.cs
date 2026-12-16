using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using MV.Common;
using UGUI.Portal.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PortalControl : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject screenList;
    [SerializeField]
    private PortalPrefabPool portalPrefabPoolPrefab;
    [SerializeField]
    private Styles styles;
    [SerializeField]
    private PopupHandler gameInfoPopup;
    [field: SerializeField]
    public RegionConfigManager RegionConfigManager { get; private set; }
    [Header("Pages")]
    [SerializeField]
    private PageMapClass[] pageMap;
    [Header("Settings")]
    [SerializeField]
    private float pageSlideTime = 0.4f;
    [SerializeField]
    private string sessionLocatorUrl;
    public Action<PortalPageType> OnPageChanged;
    private int index;
    private SessionLocator sessionLocator;
    private const bool RunTowardsLocalServer = false;

    public static PortalControl Instance { get; private set; }
    public bool Clicked { get; set; }
    public int ActiveIndex { get; set; }
    public PortalPageType ActivePortalPageType => pageMap[ActiveIndex].PageType;

    [Serializable]
    public class PageMapClass
    {
        [field: SerializeField]
        public PortalPageType PageType { get; private set; }
        [field: SerializeField]
        public int Index { get; private set; }
        [SerializeField]
        private GameObject page;

        public PageMapClass() { }
    }

    public PortalControl() { }

    private void Awake()
    {
        Instance = this;
        sessionLocator = new SessionLocator(sessionLocatorUrl);
        UnityEngine.Object.Instantiate(portalPrefabPoolPrefab);
    }

    public void ChangePage(PortalPageType portalPageType)
    {
        foreach (PageMapClass pageMapClass in pageMap)
        {
            if (pageMapClass.PageType == portalPageType)
            {
                DoChangePage(pageMapClass);
                break;
            }
        }
    }

    private void DoChangePage(PageMapClass pageMapClass)
    {
        ActiveIndex = pageMapClass.Index;
        Clicked = true;
        ScrollRect scrollRect = screenList.GetComponent<ScrollRect>();
        DOTween.To(() => scrollRect.horizontalNormalizedPosition, x => scrollRect.horizontalNormalizedPosition = x, ActiveIndex, pageSlideTime);
        OnPageChanged?.Invoke(pageMapClass.PageType);
    }

    public void OpenGameInfo(GameDto gameDto)
    {
        if (gameDto != null)
        {
            gameInfoPopup.UpdatePopup(gameDto.name, () => HandlePlayGame(gameDto));
            gameInfoPopup.FadeIn();
        }
    }

    private void HandlePlayGame(GameDto gameDto)
    {
        StartCoroutine(sessionLocator.CreateRequest(gameDto, StartGame, (string error) =>
        {
            Debug.LogError("Could not get session from session locator: " + error);
        }));
    }

    private void StartGame(SessionLocatorResponse response)
    {
        Dictionary<string, object> dictionary = new Dictionary<string, object>();
        dictionary.Add("token", response.token);
        dictionary.Add("newToken", response.sessionToken);
        dictionary.Add("newPlanetName", response.sessionID);
        dictionary.Add("planetID", response.objectID);
        dictionary.Add("profileID", response.profileID);
        dictionary.Add("isSoftLaunch", false);
        dictionary.Add("embedded", false);
        dictionary.Add("referrer", "gsm");
        dictionary.Add("language", "en_US");
        dictionary.Add("gameMode", MVGameMode.Play);
        dictionary.Add("serverIP", string.Format("{0}:{1}", response.serverIP, response.udpPort));
        dictionary.Add("pingURL", sessionLocatorUrl + response.id + "/ping/?token=" + response.sessionToken);
        dictionary.Add("disconnectURL", sessionLocatorUrl + response.id + "/leave/?token=" + response.sessionToken);
        GameSessionData gameSessionData = new GameSessionData(dictionary);
        DebugPrintGameSessionData(dictionary);
        MVGameControllerBase.SetGameSessionData(gameSessionData);
        gameObject.SetActive(false);
        MVGameControllerBase.PortalUI = true;
        MVGameControllerBase.WebPlayAsTouch = false;
        SceneManager.LoadScene("DesktopBase");
    }

    private static void DebugPrintGameSessionData(Dictionary<string, object> gameSessionData)
    {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append("### GameSessionData:\n");
        foreach (KeyValuePair<string, object> gameSessionDatum in gameSessionData)
        {
            stringBuilder.AppendFormat("{0} - {1}\n", gameSessionDatum.Key, gameSessionDatum.Value);
        }
        Debug.Log(stringBuilder);
    }
}
