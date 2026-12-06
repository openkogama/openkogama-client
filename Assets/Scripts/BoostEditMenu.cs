using System;
using System.Collections.Generic;
using MV.WorldObject.GamePassSystem.GamePassEarnings;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterSettingTypes;
using UnityEngine;
using UnityEngine.UI;

public class BoostEditMenu : MonoBehaviour
{
    [SerializeField]
    private BoostEditMenuItem boostPrefab;
    [SerializeField]
    private RectTransform boostItemsScrollRect;
    [SerializeField]
    private RectTransform boostItemsContent;
    private List<BoostEditMenuItem> boostItems = new List<BoostEditMenuItem>();

    public BoostEditMenu() { }

    public void Start() { }

    private void UpdateEarningsData(ProjectEarningsReport projectEarningsReport)
    {
        for (int i = 0; i < boostItems.Count; i++)
        {
            boostItems[i].UpdateEarningsText(projectEarningsReport);
        }
    }

    private void OnProjectEarningsUpdatedCallback(ProjectEarningsReport projectEarningsReport)
    {
        GamePassesProjectEarningsManager.OnEarningsDataUpdated = (Action<ProjectEarningsReport>)Delegate.Remove(GamePassesProjectEarningsManager.OnEarningsDataUpdated, new Action<ProjectEarningsReport>(OnProjectEarningsUpdatedCallback));
        UpdateEarningsData(projectEarningsReport);
    }

    private void OnDestroy()
    {
        GamePassesProjectEarningsManager.OnEarningsDataUpdated = (Action<ProjectEarningsReport>)Delegate.Remove(GamePassesProjectEarningsManager.OnEarningsDataUpdated, new Action<ProjectEarningsReport>(OnProjectEarningsUpdatedCallback));
    }
}
