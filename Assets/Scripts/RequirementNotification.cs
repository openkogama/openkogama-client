using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class RequirementNotification : Notification
{
    [SerializeField]
    private Sprite OnSprite;
    [SerializeField]
    private Sprite OffSprite;
    [SerializeField]
    private RectTransform Layout;
    [SerializeField]
    private NotificationRequirementPanel LevelPanel;
    [SerializeField]
    private NotificationRequirementPanel GamecoinPanel;
    [SerializeField]
    private NotificationRequirementPanel StarPanel;
    [SerializeField]
    private NotificationRequirementPanel TeamPanel;
    [SerializeField]
    private NotificationRequirementPanel GameTierPanel;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;
    [SerializeField]
    private UnityEngine.UI.Text Label;
    private List<GameObject> PanelsToDestroy;

    protected override NotificationLifetime Lifetime { get => default; }

    public RequirementNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void ShowGameCoinRequirement(int gameCoins) { }
    private void ShowStarRequirement(int stars) { }
    private void ShowTeamRequirement(MVTeam team) { }
    private void ShowLevelRequirement(int level) { }
    private void ShowGameTierRequirement(GamePassTier tier) { }
    private GameObject InstantiatePanel(NotificationRequirementPanel panel) { return default; }
}
