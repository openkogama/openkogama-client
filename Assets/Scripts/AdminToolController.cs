using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AdminToolController : MonoBehaviour
{
    [SerializeField]
    private Dropdown presetBansDropdown;
    [SerializeField]
    private Dropdown banDurationMultiplier;
    [SerializeField]
    private UnityEngine.UI.Text playerName;
    [SerializeField]
    private InputField duration;
    [SerializeField]
    private InputField reason;
    [SerializeField]
    private UnityEngine.UI.Button ownerKickButton;
    private static readonly Dictionary<string, int> durationMultiplier;
    private static readonly Dictionary<string, DefaultBan> defaultBanLookup;

    private struct DefaultBan
    {
        public string BanReason;
        public string BanDuration;
        public string BanDurationFormat;

        public DefaultBan(string reason, string duration, string format) : this() { }
    }

    public AdminToolController() { }
    static AdminToolController() { }

    public void Initialize(string playerNameString) { }
    public void OnBanClicked() { }
    public void OnKickClicked() { }
    public void OnRevokeEditRightsClicked() { }
    private void OnDefaultBanDropdownChanged(int option) { }
    private bool IsBanFieldsValid() { return default; }
    private static MVPlayer GetPlayer(string userName) { return default; }
}
