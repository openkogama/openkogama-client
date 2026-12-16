using System;
using System.Collections.Generic;
using UGUI.Portal.Scripts;
using UnityEngine;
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
    public PortalPageType ActivePortalPageType { get => default; }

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

    private void Awake() { }
    public void ChangePage(PortalPageType portalPageType) { }
    private void DoChangePage(PageMapClass pageMapClass) { }
    public void OpenGameInfo(GameDto gameDto) { }
    private void HandlePlayGame(GameDto gameDto) { }
    private void StartGame(SessionLocatorResponse response) { }
    private static void DebugPrintGameSessionData(Dictionary<string, object> gameSessionData) { }
}
