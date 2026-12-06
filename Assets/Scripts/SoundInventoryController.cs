using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class SoundInventoryController : MonoBehaviour, IHandleSettingChanged
{
    private InventoryController inventoryController;
    private readonly Dictionary<int, TabState> tabs = new Dictionary<int, TabState>();
    private int selectedTab;
    private readonly Dictionary<int, List<SoundTabInfo>> soundTabInfos = new Dictionary<int, List<SoundTabInfo>>();
    [SerializeField]
    private InventoryController inventoryControllerPrefab;
    [SerializeField]
    private int numberOfSlotsPrPage;
    [SerializeField]
    private SoundViewItem soundViewItemPrefab;
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private StreamedAudioClipList audioUrls;
    private List<StreamedAudioClipInfo> urls;
    private readonly Dictionary<int, int> categorysAmount = new Dictionary<int, int>();
    private string originalURL;
    private readonly Dictionary<string, int> categoryToNameCombinations = new Dictionary<string, int>();

    public SoundInventoryController() { }

    public void Initialize(int woID, GameObject root) { }
    private static void DebugPrintSound(Dictionary<object, object> data) { }

    public void UpdateContent()
    {
        List<SoundViewItem> componentsOfSlotsWithType = inventoryController.GetComponentsOfSlotsWithType<SoundViewItem>();
        for (int i = 0; i < componentsOfSlotsWithType.Count; i++)
        {
            componentsOfSlotsWithType[i].UnsubscribePendingDownloads();
        }
        inventoryController.Clear();
        inventoryController.SelectTab(selectedTab, tabs[selectedTab].currentPage, tabs[selectedTab].MaxPages);
        OnSettingChanged("url", originalURL);
        List<SoundTabInfo> list = soundTabInfos[selectedTab];
        int num = categorysAmount[selectedTab];
        for (int j = 0; j < num; j++)
        {
            if (tabs[selectedTab].SlotIndexIsInRange(j))
            {
                SoundViewItem soundViewItem = UnityEngine.Object.Instantiate(soundViewItemPrefab);
                soundViewItem.Initialize(list[j], originalURL, SetNewOriginalUrl);
                inventoryController.AddObject(soundViewItem.gameObject, j % numberOfSlotsPrPage);
            }
        }
    }

    private void SetNewOriginalUrl(string url)
    {
        originalURL = url;
        UpdateContent();
    }

    private void PageTurned(int dir)
    {
        if (tabs[selectedTab].UpdatePage(dir))
        {
            UpdateContent();
        }
    }

    private void TabSelected(int tab)
    {
        if (selectedTab != tab)
        {
            selectedTab = tab;
            UpdateContent();
        }
    }

    public void OnSettingChanged(string key, object value)
    {
        settingsBase.OnSettingChanged(key, Convert.ToString(value));
    }
}
